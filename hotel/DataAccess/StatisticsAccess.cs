using Dapper;

public static class StatisticsAccess
{
    public static (
        List<ReservationModel> Reservations,
        List<AccountModel> Accounts,
        List<RoomModel> Rooms,
        List<ReservationRoomModel> ReservationRooms,
        List<ReviewModel> Reviews,
        List<FacilityModel> Facilities,
        List<FacilityReservationModel> FacilityReservations,
        List<FacilityServiceModel> FacilityServices
    ) GetResortStatisticsData(int? resortLocationId = null)
    {
        using var connection = DatabaseInitializer.Connect();
        using var results = connection.QueryMultiple(
            @"
            SELECT Reservation_Id AS ReservationId, ReservationCode, User_Id AS UserId,
                   CheckInDate, CheckOutDate, Adults, Children, TotalCost, Status
            FROM Reservation
            WHERE (@ResortLocationId IS NULL OR ResortLocationId = @ResortLocationId);

            SELECT Account_Id AS Id, User_Id AS UserId, Role
            FROM Account
            WHERE (@ResortLocationId IS NULL OR User_Id IN (
                SELECT User_Id FROM Reservation WHERE ResortLocationId = @ResortLocationId
            ));

            SELECT Room_Id AS RoomId, Room_Type_Id, RoomNumber, Status
            FROM Room
            WHERE (@ResortLocationId IS NULL OR ResortLocationId = @ResortLocationId);

            SELECT rr.Reservation_Id AS ReservationId, rr.Room_Id AS RoomId
            FROM Reservation_Room rr JOIN Reservation r ON r.Reservation_Id = rr.Reservation_Id
            WHERE (@ResortLocationId IS NULL OR r.ResortLocationId = @ResortLocationId);

            SELECT rv.Review_Id AS ReviewId, rv.Reservation_Id AS ReservationId,
                   rv.Rating, rv.Feedback, rv.CreatedAt
            FROM Review rv JOIN Reservation r ON r.Reservation_Id = rv.Reservation_Id
            WHERE (@ResortLocationId IS NULL OR r.ResortLocationId = @ResortLocationId);

            SELECT Facility_Id AS FacilityId, Name
            FROM Facility
            WHERE (@ResortLocationId IS NULL OR ResortLocationId = @ResortLocationId);

            SELECT fr.Facility_Reservation_Id AS FacilityReservationId,
                   fr.Reservation_Id AS ReservationId, fr.Facility_Id AS FacilityId,
                   fr.Facility_Service_Id AS FacilityServiceId, fr.ReservationDate, fr.Status
            FROM Facility_Reservation fr JOIN Reservation r ON r.Reservation_Id = fr.Reservation_Id
            WHERE (@ResortLocationId IS NULL OR r.ResortLocationId = @ResortLocationId);

            SELECT fs.Facility_Service_Id AS FacilityServiceId, fs.Facility_Id AS FacilityId, fs.Name
            FROM Facility_Service fs JOIN Facility f ON f.Facility_Id = fs.Facility_Id
            WHERE (@ResortLocationId IS NULL OR f.ResortLocationId = @ResortLocationId);", new { ResortLocationId = resortLocationId }
        );

        return (
            results.Read<ReservationModel>().ToList(),
            results.Read<AccountModel>().ToList(),
            results.Read<RoomModel>().ToList(),
            results.Read<ReservationRoomModel>().ToList(),
            results.Read<ReviewModel>().ToList(),
            results.Read<FacilityModel>().ToList(),
            results.Read<FacilityReservationModel>().ToList(),
            results.Read<FacilityServiceModel>().ToList()
        );
    }
}