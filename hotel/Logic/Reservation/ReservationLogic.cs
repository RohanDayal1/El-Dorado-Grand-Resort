public class ReservationLogic
{
    public IEnumerable<ReservationModel> GetByUserId(int userId)
    {
        return ReservationsAccess.GetByUserId(userId);
    }

    public ReservationModel? GetOverviewByEmailAndCode(
        string email,
        string reservationCode
    )
    {
        return ReservationsAccess.GetOverviewByEmailAndCode(email, reservationCode);
    }

    public List<ReservationDateErrors> ValidateDates(
        DateTime checkInDate,
        DateTime checkOutDate,
        DateTime today
    )
    {
        return ReservationValidator.ValidateDate(checkInDate, checkOutDate, today);
    }

    public List<GuestCountErrors> ValidateGuestCounts(int adults, int children)
    {
        return GuestValidator.ValidateGuestCount(adults, children);
    }

    public List<GuestDetailsErrors> ValidateGuestDetails(UserModel user, DateTime today)
    {
        return GuestValidator.ValidateGuestDetails(user, today);
    }

    public List<RoomQuantityErrors> ValidateRoomQuantity(int quantity, int availableQuantity)
    {
        return ReservationValidator.ValidateRoomQuantity(quantity, availableQuantity);
    }

    public List<RoomSelectionErrors> ValidateRoomSelection(
        int adults,
        int children,
        List<ReservationRoomModel> selectedRooms,
        List<RoomModel> availableRooms,
        List<RoomTypeModel> roomTypes
    )
    {
        var errors = ValidateSelectedRoomData(
            selectedRooms,
            availableRooms,
            roomTypes
        );
        if (errors.Count > 0)
            return errors;

        var selectedTypes = GetSelectedRoomTypes(selectedRooms, availableRooms, roomTypes);
        int totalCapacity = CalculateTotalCapacity(selectedTypes);
        return ReservationValidator.ValidateRoomSelection(
            adults,
            children,
            selectedRooms.Count,
            totalCapacity
        );
    }

    public int CalculateTotalCapacity(List<RoomTypeModel> selectedRoomTypes)
    {
        return selectedRoomTypes.Sum(type => type.Capacity);
    }

    public decimal CalculateRoomCost(
        RoomTypeModel roomType,
        DateTime checkInDate,
        DateTime checkOutDate
    )
    {
        int nights = (checkOutDate.Date - checkInDate.Date).Days;
        return roomType.PricePerNight * nights;
    }

    public decimal CalculateTotalCost(
        DateTime checkInDate,
        DateTime checkOutDate,
        List<RoomTypeModel> selectedRoomTypes
    )
    {
        decimal totalCost = 0m;
        foreach (var type in selectedRoomTypes)
        {
            totalCost += CalculateRoomCost(type, checkInDate, checkOutDate);
        }
        return totalCost;
    }

    public List<RoomSelectionErrors> ValidateSelectedRoomData(
        List<ReservationRoomModel> selectedRooms,
        List<RoomModel> availableRooms,
        List<RoomTypeModel> roomTypes
    )
    {
        return ReservationValidator.ValidateSelectedRoomData(
            selectedRooms,
            availableRooms,
            roomTypes
        );
    }

    public List<RoomTypeModel> GetSelectedRoomTypes(
        List<ReservationRoomModel> selectedRooms,
        List<RoomModel> availableRooms,
        List<RoomTypeModel> roomTypes)
    {
        var selectedTypes = new List<RoomTypeModel>();
        foreach (var selected in selectedRooms)
        {
            var room = availableRooms.First(room => room.RoomId == selected.RoomId);
            var type = roomTypes.First(type => type.Room_Type_Id == room.Room_Type_Id);
            selectedTypes.Add(type);
        }
        return selectedTypes;
    }

    public ReservationModel ConfirmGuestReservation(
        UserModel user,
        DateTime checkInDate,
        DateTime checkOutDate,
        int adults,
        int children,
        List<ReservationRoomModel> selectedRooms,
        DateTime today,
        string? discountCodeUsed,
        int resortLocationId = 1
    )
    {
        return ConfirmReservation(
            user,
            checkInDate,
            checkOutDate,
            adults,
            children,
            selectedRooms,
            today,
            false,
            0,
            discountCodeUsed,
            resortLocationId
        );
    }

    public ReservationModel ConfirmAccountReservation(
        AccountModel account,
        DateTime checkInDate,
        DateTime checkOutDate,
        int adults,
        int children,
        List<ReservationRoomModel> selectedRooms,
        DateTime today,
        int pointsUsed,
        string? discountCodeUsed,
        int resortLocationId = 1
    )
    {
        UserModel user =
            new AccountsLogic().GetGuestDetails(account)
            ?? throw new InvalidOperationException("The account has no guest details.");

        return ConfirmReservation(
            user,
            checkInDate,
            checkOutDate,
            adults,
            children,
            selectedRooms,
            today,
            true,
            pointsUsed,
            discountCodeUsed,
            resortLocationId
        );
    }

    private ReservationModel ConfirmReservation(
        UserModel user,
        DateTime checkInDate,
        DateTime checkOutDate,
        int adults,
        int children,
        List<ReservationRoomModel> selectedRooms,
        DateTime today,
        bool useExistingUser,
        int pointsUsed,
        string? discountCodeUsed,
        int resortLocationId
    )
    {
        ResortLocationModel? location = ResortLocationsAccess.GetById(resortLocationId);
        if (location == null || !location.IsActive)
            throw new InvalidOperationException("The selected resort location is not available.");

        List<RoomModel> availableRooms = RoomsAccess.GetAvailableRooms(checkInDate, checkOutDate, null, resortLocationId);
        List<RoomTypeModel> roomTypes = RoomsAccess.GetRoomTypes(resortLocationId);

        bool isValid =
            ValidateDates(checkInDate, checkOutDate, today).Count == 0
            && ValidateGuestCounts(adults, children).Count == 0
            && ValidateGuestDetails(user, today).Count == 0
            && ValidateRoomSelection(
                adults,
                children,
                selectedRooms,
                availableRooms,
                roomTypes
            ).Count == 0;

        if (!isValid)
            throw new InvalidOperationException("The reservation data is not valid.");

        var selectedTypes = GetSelectedRoomTypes(selectedRooms, availableRooms, roomTypes);
        decimal cost = CalculateTotalCost(
            checkInDate,
            checkOutDate,
            selectedTypes
        );

        int discountPercentage = 0;
        if (discountCodeUsed != null)
        {
            List<DiscountCodeErrors> errors = new DiscountCodeLogic().ValidateCodeForBooking(discountCodeUsed);
            if (errors.Count > 0)
                throw new InvalidOperationException("The discount code is not valid.");

            DiscountCodeModel discountcode = new DiscountCodeLogic().GetDiscountCode(discountCodeUsed)!;
            discountPercentage = discountcode.Percentage;
        }

        cost = cost - new DiscountCodeLogic().CalculateCodeDiscount(cost, discountPercentage);

        var reservation = new ReservationModel
        {
            ReservationCode = GenerateReservationCode(),
            CheckInDate = checkInDate.Date,
            CheckOutDate = checkOutDate.Date,
            Adults = adults,
            Children = children,
            TotalCost = cost - new LoyaltyLogic().CalculatePointsDiscount(pointsUsed),
            Status = "confirmed",
            PointsUsed = pointsUsed,
            DiscountCodeUsed = discountCodeUsed,
            DiscountPercentage = discountPercentage,
            ResortLocationId = resortLocationId
        };

        reservation.ReservationId = useExistingUser
            ? ReservationsAccess.SaveReservationForUser(user.UserId, reservation, selectedRooms)
            : ReservationsAccess.SaveGuestReservation(user, reservation, selectedRooms);

        return reservation;
    }

    private string GenerateReservationCode()
    {
        const string characters = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        string code;

        do
        {
            code = "";
            for (int i = 0; i < 6; i++)
                code += characters[Random.Shared.Next(characters.Length)];
        } while (ReservationsAccess.ReservationCodeExists(code));

        return code;
    }

    public ReservationModel? GetByReservationCode(string reservationCode)
    {
        return ReservationsAccess.GetByReservationCode(reservationCode.ToUpper());
    }

    public List<ReservationRoomModel> GetRooms(int reservationId)
    {
        return ReservationsAccess.GetRooms(reservationId);
    }

    public bool CanShortenReservation(ReservationModel reservation, DateTime newCheckOutDate)
    {
        return reservation.Status == "confirmed" && newCheckOutDate.Date > DateTime.Today && newCheckOutDate.Date > reservation.CheckInDate.Date && newCheckOutDate.Date < reservation.CheckOutDate.Date;
    }

    public void UpdateReservation(ReservationModel reservation, List<ReservationRoomModel> selectedRooms, List<RoomModel> availableRooms, List<RoomTypeModel> roomTypes)
    {
        List<RoomSelectionErrors> errors = ValidateRoomSelection(reservation.Adults, reservation.Children, selectedRooms, availableRooms, roomTypes);

        if (errors.Count > 0)
        {
            Console.WriteLine("The selected rooms are not available.");
            return;
        }

        List<RoomTypeModel> selectedTypes = GetSelectedRoomTypes(selectedRooms, availableRooms, roomTypes);

        reservation.TotalCost = CalculateTotalCost(reservation.CheckInDate, reservation.CheckOutDate, selectedTypes);

        reservation.TotalCost -= new DiscountCodeLogic().CalculateCodeDiscount(reservation.TotalCost, reservation.DiscountPercentage);

        reservation.PointsUsed = new LoyaltyLogic().LimitPointsToCost(reservation.PointsUsed, reservation.TotalCost);
        decimal discount = new LoyaltyLogic().CalculatePointsDiscount(reservation.PointsUsed);
        reservation.TotalCost -= discount;

        ReservationsAccess.UpdateReservation(reservation, selectedRooms);
    }

    public bool CanCancelReservation(ReservationModel reservation)
    {
        if (reservation.Status != "confirmed")
            return false;

        TimeSpan timeUntilArrival = reservation.CheckInDate.Date - DateTime.Now;

        return timeUntilArrival.TotalHours >= 48;
    }

    public bool CancelReservation(int reservationId)
    {
        ReservationModel? reservation = ReservationsAccess.GetById(reservationId);

        if (reservation == null || !CanCancelReservation(reservation))
            return false;

        return ReservationsAccess.CancelReservation(reservationId);
    }

    public ReservationModel? GetReservationById(int reservationId)
    {
        ReservationModel? reservation = ReservationsAccess.GetById(reservationId);
        return reservation;
    }
}
