using Dapper;

public static class RoomsAccess
{
    public static List<RoomTypeModel> GetRoomTypes(int resortLocationId = 1)
    {
        using var connection = DatabaseInitializer.Connect();

        return connection
            .Query<RoomTypeModel>(
                @"
            SELECT Room_Type_Id, Name, Description,
                   Capacity, PricePerNight, BedType
            FROM Room_Type WHERE Room_Type_Id IN (SELECT Room_Type_Id FROM Room WHERE ResortLocationId = @ResortLocationId);", new { ResortLocationId = resortLocationId }
            )
            .ToList();
    }

    public static List<RoomModel> GetAvailableRooms(DateTime checkInDate, DateTime checkOutDate, int? reservationId = null, int resortLocationId = 1)
    {
        using var connection = DatabaseInitializer.Connect();

        return connection
            .Query<RoomModel>(
                @"
            SELECT Room_Id AS RoomId, Room_Type_Id, RoomNumber, ResortLocationId
            FROM Room
            WHERE Room_Id NOT IN (
                SELECT rr.Room_Id
                FROM Reservation_Room rr
                JOIN Reservation r ON r.Reservation_Id = rr.Reservation_Id
                WHERE r.Status = 'confirmed'
                  AND r.CheckInDate < @CheckOut
                  AND r.CheckOutDate > @CheckIn
                  AND (@ReservationId IS NULL OR r.Reservation_Id != @ReservationId)
            )
            AND ResortLocationId = @ResortLocationId
            AND Status = @status
            ORDER BY RoomNumber;",
                new
                {
                    CheckIn = checkInDate.ToString("yyyy-MM-dd"),
                    CheckOut = checkOutDate.ToString("yyyy-MM-dd"),
                    ReservationId = reservationId,
                    ResortLocationId = resortLocationId,
                    status = "active"
                }
            )
            .ToList();
    }

    public static List<RoomModel> GetByReservationId(int reservationId)
    {
        using var connection = DatabaseInitializer.Connect();

        return connection.Query<RoomModel>(
            @"
            SELECT rm.Room_Id AS RoomId, rm.Room_Type_Id, rm.RoomNumber, rm.ResortLocationId
            FROM Reservation_Room rr
            JOIN Room rm ON rm.Room_Id = rr.Room_Id
            WHERE rr.Reservation_Id = @ReservationId
            ORDER BY rm.RoomNumber;",
            new { ReservationId = reservationId }
        ).ToList();
    }
}