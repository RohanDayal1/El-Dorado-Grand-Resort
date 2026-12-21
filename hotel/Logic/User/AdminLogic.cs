public class AdminLogic
{
    public bool IsAdmin(AccountModel? account)
    {
        if (account == null)
        {
            return false;
        }
        return account.Role == "resort_manager";
    }

    public List<UserModel> GetAllGuests()
    {
        return AdminAccess.GetAllGuest();
    }

    public List<ReservationModel> ShowAllReservation(int? resortLocationId = null)
    {
        return AdminAccess.GetAllReservation(resortLocationId);
    }

    public ReservationModel? GetReservation(string reservationcode)
    {
        return AdminAccess.GetReservation(reservationcode);
    }

    public List<AdminReservationErrors> CancelReservation(string reservationcode)
    {
        var reservation = AdminAccess.GetReservation(reservationcode);
        List<AdminReservationErrors> errors = ValidateCancel(reservation);
        if (errors.Count == 0)
        {
            AdminAccess.CancelReservation(reservationcode);
        }
        return errors;
    }

    public List<AdminReservationErrors> EditReservation(string reservationcode, DateTime newCheckInDate, DateTime newCheckOutDate)
    {
        ReservationModel? currentReservation = AdminAccess.GetReservation(reservationcode);
        List<AdminReservationErrors> errors = ValidateEdit(currentReservation, newCheckInDate, newCheckOutDate, DateTime.Today);
        if (errors.Count > 0)
        {
            return errors;
        }

        Dictionary<int, int> roomIdReplacements = new();
        List<int> currentRoomIds = AdminAccess.GetRoomIdsByReservationId(currentReservation.ReservationId).ToList();
        foreach (var roomId in currentRoomIds)
        {
            bool foundOtherRoom = false;
            List<ReservationModel> roomIdReservations = AdminAccess.GetReservationsByRoomId(roomId);
            
            bool currentRoomisFree = IsRoomFree(roomIdReservations, newCheckInDate, newCheckOutDate, currentReservation.ReservationId);
            if (!currentRoomisFree)
            {
                List<int> otherRooms = AdminAccess.GetActiveRoomOfSameType(roomId).ToList();

                foreach (int otherRoomId in otherRooms)
                {
                    if (currentRoomIds.Contains(otherRoomId) || roomIdReplacements.ContainsValue(otherRoomId))
                    {
                        continue;
                    }
                    List<ReservationModel> otherRoomIdReservations = AdminAccess.GetReservationsByRoomId(otherRoomId);
                    bool isOtherRoomFree = IsRoomFree(otherRoomIdReservations, newCheckInDate, newCheckOutDate, currentReservation.ReservationId);
                    if (isOtherRoomFree)
                    {
                        foundOtherRoom = true;
                        roomIdReplacements.Add(roomId, otherRoomId);
                        break;
                    }
                }
                if (!foundOtherRoom)
                {
                    errors.Add(AdminReservationErrors.NoRoomAvailable);
                    return errors;
                }
            }
        }

        List<RoomTypeModel> roomTypes = new();
        foreach (var roomId in currentRoomIds)
        {
            int newRoomId = roomId;
            if (roomIdReplacements.ContainsKey(roomId))
            {
                newRoomId = roomIdReplacements[roomId];
            }
            RoomTypeModel? roomType = AdminAccess.GetRoomTypeByRoomId(newRoomId);
            roomTypes.Add(roomType);
        }

        decimal newFullPrice = new ReservationLogic().CalculateTotalCost(newCheckInDate, newCheckOutDate, roomTypes);

        decimal priceAfterCodeDiscount = newFullPrice - new DiscountCodeLogic().CalculateCodeDiscount(newFullPrice, currentReservation.DiscountPercentage);

        currentReservation.CheckInDate = newCheckInDate;
        currentReservation.CheckOutDate = newCheckOutDate;

        currentReservation.PointsUsed = new LoyaltyLogic().LimitPointsToCost(currentReservation.PointsUsed, priceAfterCodeDiscount);
        decimal discount = new LoyaltyLogic().CalculatePointsDiscount(currentReservation.PointsUsed);
        currentReservation.TotalCost = priceAfterCodeDiscount - discount;

        AdminAccess.SaveReservationEdit(currentReservation, roomIdReplacements);

        return errors;
    }

    public bool IsRoomFree(List<ReservationModel> reservations, DateTime newcheckin, DateTime newcheckout, int reservationIdToSkip)
    {
        foreach (ReservationModel reservation in reservations)
        {
            if (reservation.Status == "cancelled")
            {
                continue;
            }
            if (reservation.ReservationId == reservationIdToSkip)
            {
                continue;
            }
            if (newcheckin >= reservation.CheckOutDate || newcheckout <= reservation.CheckInDate)
            {
                continue;
            }
            return false;
        }
        return true;
    }

    public List<AdminReservationErrors> ValidateEdit(
        ReservationModel? reservation, DateTime newcheckin, DateTime newcheckout, DateTime today)
    {
        return AdminReservationValidator.ValidateEdit(reservation, newcheckin, newcheckout, today);
    }

    public List<AdminReservationErrors> ValidateCancel(ReservationModel? reservation)
    {
        return AdminReservationValidator.ValidateCancel(reservation);
    }

    public List<RoomDetailModel> GetAllRooms()
    {
        return AdminAccess.GetAllRoom();
    }

    public List<RoomTypeModel> GetAllRoomTypes()
    {
        return AdminAccess.GetAllRoomType();
    }

    public void AddRoom(RoomModel room)
    {
        AdminAccess.SaveRoom(room);
    }

    public void AddRoomType(RoomTypeModel roomtype)
    {
        AdminAccess.SaveRoomType(roomtype);
    }

    public List<int> GetAllRoomNumbers(int resortLocationId)
    {
        return AdminAccess.GetAllRoomNumbers(resortLocationId);
    }

    public RoomModel? GetRoomByRoomNumber(int roomnumber, int resortLocationId)
    {
        return AdminAccess.GetRoomByRoomNumber(roomnumber, resortLocationId);
    }

    public List<RoomErrors> ValidateRoomDeactivation(int roomnumber, int resortLocationId)
    {   
        RoomModel? room = AdminAccess.GetRoomByRoomNumber(roomnumber, resortLocationId);
        List<ReservationModel> roomReservations = new();
        if (room != null)
        {
            roomReservations = AdminAccess.GetReservationsByRoomId(room.RoomId);
        }
        DateTime today = DateTime.Today;
        List<RoomErrors> errors = RoomValidator.ValidateRoomDeactivation(roomReservations, room, today);
        return errors;
    }

    public void ActivateRoom(int roomnumber, int resortLocationId)
    {
        AdminAccess.ActivateRoom(roomnumber, resortLocationId);
    }

    public void DeactivateRoom(int roomnumber, int resortLocationId)
    {
        AdminAccess.DeactivateRoom(roomnumber, resortLocationId);
    }

    public void EditRoomTypeOfRoom(int roomnumber, int roomtypeid, int resortLocationId)
    {
        AdminAccess.EditRoomTypeOfRoom(roomnumber, roomtypeid, resortLocationId);
    }

    public void EditRoomTypeInformation(RoomTypeModel roomtype)
    {
        AdminAccess.EditRoomTypeInformation(roomtype);
    }

    public List<RoomErrors> ValidateRoom(int roomnumber,List<RoomTypeModel> roomtypes, int roomtypeid, List<int> existingRoomNumbers)
    {
        return RoomValidator.ValidateRoom(roomnumber, roomtypes, roomtypeid, existingRoomNumbers);
    }

    public List<RoomTypeErrors> ValidateRoomType(RoomTypeModel roomtype)
    {
        return RoomTypeValidator.ValidateRoomType(roomtype);
    }

    public bool ValidateRoomTypeId(List<RoomTypeModel> roomtypes, int roomtypeid)
    {
        return RoomValidator.ValidateRoomTypeId(roomtypes, roomtypeid);
    }


    public List<RoomDetailModel> GetFloorPlan(int resortLocationId)
    {
        List<RoomDetailModel> allRooms = GetAllRooms().Where(room => room.ResortLocationId == resortLocationId).ToList();
        DateTime today = DateTime.Today;
        foreach (RoomDetailModel room in allRooms)
        {
            List<ReservationModel> reservations = AdminAccess.GetReservationsByRoomId(room.RoomId);
            room.RoomAvailability = CheckRoomAvailability(room.Status, reservations, today);
        }
        return allRooms;
    }

    public RoomAvailability CheckRoomAvailability(string roomstatus, List<ReservationModel> reservations, DateTime today)
    {
        if (roomstatus == "inactive")
        {
            return RoomAvailability.Maintenance;
        }
        
        bool hasFutureReservation = false;
        foreach (ReservationModel reservation in reservations)
        {
            if (reservation.Status == "confirmed" && reservation.CheckInDate <= today && reservation.CheckOutDate > today)
            {
                return RoomAvailability.Occupied;
            }
            if (reservation.Status == "confirmed" && reservation.CheckInDate > today)
            {
                hasFutureReservation = true;
            }
        }

        if (hasFutureReservation)
        {
            return RoomAvailability.Reserved;
        }
        return RoomAvailability.Available;
    }

}
