using Microsoft.Data.Sqlite;
using Dapper;
using System.Data;

public static class AdminAccess
{
    public static List<UserModel> GetAllGuest()
    {
        using var connection = DatabaseInitializer.Connect();
        connection.Open();

        const string sql = @"SELECT User_Id AS UserId,
                        First_Name AS FirstName,
                        Last_Name AS LastName,
                        Email,
                        Phone,
                        Date_Of_Birth AS DateOfBirth
                        FROM User";

        List<UserModel> AllGuests = connection.Query<UserModel>(sql).ToList();
        return AllGuests;
    }

    public static List<ReservationModel> GetAllReservation(int? resortLocationId = null)
    {
        using var connection = DatabaseInitializer.Connect();
        connection.Open();

        const string sql = @"SELECT Reservation_Id AS ReservationId,
                            ReservationCode,
                            Reservation.ResortLocationId,
                            ResortLocation.Name AS ResortLocationName,
                            User.First_Name as FirstName,
                            User.Last_Name as LastName,
                            CheckInDate,
                            CheckOutDate,
                            Adults,
                            Children,
                            TotalCost,
                            Status
                            FROM Reservation
                            INNER JOIN User ON Reservation.User_Id = User.User_Id
                            INNER JOIN ResortLocation ON ResortLocation.ResortLocationId = Reservation.ResortLocationId
                            WHERE (@ResortLocationId IS NULL OR Reservation.ResortLocationId = @ResortLocationId)";
    
        List<ReservationModel> AllReservation = connection.Query<ReservationModel>(sql, new { ResortLocationId = resortLocationId }).ToList();
        return AllReservation;
    }

    public static ReservationModel? GetReservation(string reservationcode)
    {
        using var connection = DatabaseInitializer.Connect();
        connection.Open();

        const string sql = @"SELECT Reservation_Id AS ReservationId,
                            ReservationCode,
                            Reservation.ResortLocationId,
                            ResortLocation.Name AS ResortLocationName,
                            User.First_Name as FirstName,
                            User.Last_Name as LastName,
                            CheckInDate,
                            CheckOutDate,
                            Adults,
                            Children,
                            TotalCost,
                            Status,
                            PointsUsed,
                            DiscountCodeUsed,
                            DiscountPercentage
                            FROM Reservation
                            INNER JOIN User ON Reservation.User_Id = User.User_Id
                            INNER JOIN ResortLocation ON ResortLocation.ResortLocationId = Reservation.ResortLocationId
                            WHERE ReservationCode = @reservationCode";
        ReservationModel? reservation = connection.QueryFirstOrDefault<ReservationModel>(sql, new {reservationCode = reservationcode});
        return reservation;
    }

    public static void CancelReservation(string reservationcode)
    {
        using var connection = DatabaseInitializer.Connect();
        connection.Open();
        const string sql = @"UPDATE Reservation SET Status = 'cancelled' WHERE ReservationCode = @reservationCode";
        connection.Execute(sql, new {reservationCode = reservationcode});
    }

    public static void SaveReservationEdit(ReservationModel reservation, Dictionary<int, int> roomIdReplacements)
    {
        using var connection = DatabaseInitializer.Connect();
        connection.Open();
        using var transaction = connection.BeginTransaction();

        const string sql = @"UPDATE Reservation 
                    SET CheckInDate = @CheckInDate, 
                    CheckOutDate = @CheckOutDate,
                    TotalCost = @TotalCost,
                    PointsUsed = @PointsUsed
                    WHERE Reservation_Id = @ReservationId";
        connection.Execute(sql, 
        new
        {
            CheckInDate = reservation.CheckInDate.ToString("yyyy-MM-dd"),
            CheckOutDate = reservation.CheckOutDate.ToString("yyyy-MM-dd"),
            reservation.TotalCost,
            reservation.PointsUsed,
            reservation.ReservationId
        }, transaction);

        foreach (var (oldroomid, newroomid) in roomIdReplacements)
        {
            SwapRoom(connection, transaction, reservation.ReservationId, oldroomid, newroomid);
        }
        transaction.Commit();
    }

    public static void SwapRoom(
        SqliteConnection connection, 
        SqliteTransaction transaction,
        int reservationid, 
        int oldroomid, 
        int newroomid)
    {
        const string sql = @"UPDATE Reservation_Room
                            SET Room_Id = @newRoomId
                            WHERE Reservation_Id = @ReservationId 
                            AND Room_Id = @oldRoomId";
        connection.Execute(sql, 
        new 
        {
            newRoomId = newroomid,
            ReservationId = reservationid,
            oldRoomId = oldroomid
        }, transaction);
    }

    public static List<int> GetRoomIdsByReservationId(int id)
    {
        using var connection = DatabaseInitializer.Connect();
        connection.Open();
        List<int> room = connection.Query<int>(@"SELECT Room_Id 
                                                FROM Reservation_Room 
                                                WHERE Reservation_Id = @reservationId", 
                                                new {reservationId = id}).ToList();
        return room;
    }

    public static List<ReservationModel> GetReservationsByRoomId(int roomid)
    {
        using var connection = DatabaseInitializer.Connect();
        connection.Open();
        const string sql = @"SELECT Reservation.Reservation_Id AS ReservationId, 
                            Reservation.CheckInDate, 
                            Reservation.CheckOutDate, 
                            TotalCost, 
                            Status
                            FROM Reservation 
                            INNER JOIN Reservation_Room ON Reservation.Reservation_Id = Reservation_Room.Reservation_Id
                            WHERE Reservation_Room.Room_Id = @roomId";

        List<ReservationModel> reservations = connection.Query<ReservationModel>(sql, new {roomId = roomid}).ToList();
        return reservations;
    }

    public static List<int> GetActiveRoomOfSameType(int roomid)
    {
        using var connection = DatabaseInitializer.Connect();
        connection.Open();

        const string sql = @"SELECT Room_Id AS RoomId 
                            FROM Room 
                            WHERE Room_Type_Id = (SELECT Room_Type_id FROM Room WHERE Room_Id = @roomId)
                            AND ResortLocationId = (SELECT ResortLocationId FROM Room WHERE Room_Id = @roomId)
                            AND Room.Status = @status";

        List<int> roomIdWithSameType = connection.Query<int>(sql, new {roomId = roomid, status = "active"}).ToList();
        return roomIdWithSameType;
    }

    public static RoomTypeModel? GetRoomTypeByRoomId(int roomid)
    {
        using var connection = DatabaseInitializer.Connect();
        connection.Open();
        const string sql = @"SELECT rt.Room_Type_Id, 
                            rt.Name, 
                            rt.Description, 
                            rt.Capacity, 
                            rt.PricePerNight,
                            rt.BedType
                            FROM Room
                            INNER JOIN Room_Type rt on Room.Room_Type_Id = rt.Room_Type_Id
                            WHERE Room_Id = @RoomId";

        RoomTypeModel? roomType = connection.QueryFirstOrDefault<RoomTypeModel>(sql, new {RoomId = roomid});
        return roomType;
    }

    public static List<RoomDetailModel> GetAllRoom()
    {
        using var connection = DatabaseInitializer.Connect();
        connection.Open();

        const string sql = @"SELECT Room_Id AS RoomId,
                            Room.Room_Type_Id,
                            Room.ResortLocationId,
                            rl.Name AS ResortLocationName,
                            RoomNumber,
                            rt.Name,
                            rt.Capacity,
                            rt.PricePerNight,
                            rt.BedType,
                            Status
                            FROM Room
                            INNER JOIN Room_Type rt ON Room.Room_Type_Id = rt.Room_Type_Id
                            INNER JOIN ResortLocation rl ON rl.ResortLocationId = Room.ResortLocationId
                            ORDER BY rl.Name, RoomNumber";

        List<RoomDetailModel> Rooms = connection.Query<RoomDetailModel>(sql).ToList();
        return Rooms;
    }

    public static void SaveRoom(RoomModel room)
    {
        using var connection = DatabaseInitializer.Connect();
        connection.Open();

        connection.Execute(@"INSERT INTO Room (Room_Type_Id, RoomNumber, ResortLocationId)
                            VALUES (@Room_Type_Id, @RoomNumber, @ResortLocationId)", new {room.Room_Type_Id, room.RoomNumber, room.ResortLocationId});
    }

    public static List<RoomTypeModel> GetAllRoomType()
    {
        using var connection = DatabaseInitializer.Connect();
        connection.Open();

        const string sql = @"SELECT Room_Type_id,
                            Name
                            FROM Room_Type";

        List<RoomTypeModel> allRoomTypes = connection.Query<RoomTypeModel>(sql).ToList();
        return allRoomTypes;
    }

    public static void SaveRoomType(RoomTypeModel roomtype)
    {
        using var connection = DatabaseInitializer.Connect();
        connection.Open();

        connection.Execute(@"INSERT INTO Room_Type (Name, Description, Capacity, PricePerNight, BedType)
                            VALUES (@Name, @Description, @Capacity, @PricePerNight, @BedType)", 
                            new 
                            {   
                                roomtype.Name,
                                roomtype.Description,
                                roomtype.Capacity,
                                roomtype.PricePerNight,
                                roomtype.BedType
                            });
    }

    public static List<int> GetAllRoomNumbers(int resortLocationId)
    {
        using var connection = DatabaseInitializer.Connect();
        connection.Open();

        List<int> activeRoomNumbers = connection.Query<int>("SELECT RoomNumber FROM Room WHERE ResortLocationId = @resortLocationId", 
                                                        new {resortLocationId}).ToList();
        return activeRoomNumbers;
    }

    public static void ActivateRoom(int roomnumber, int resortLocationId)
    {
        using var connection = DatabaseInitializer.Connect();
        connection.Open();

        connection.Execute(@"UPDATE Room 
                            SET Status = @status 
                            WHERE RoomNumber = @roomNumber
                            AND ResortLocationId = @resortLocationId", 
                            new 
                            {
                                status = "active", 
                                roomNumber = roomnumber,
                                resortLocationId
                            });
    }

    public static void DeactivateRoom(int roomnumber, int resortLocationId)
    {
        using var connection = DatabaseInitializer.Connect();
        connection.Open();

        connection.Execute(@"UPDATE Room 
                            SET Status = @status 
                            WHERE RoomNumber = @roomNumber
                            AND ResortLocationId = @resortLocationId", 
                            new 
                            {
                                status = "inactive",
                                roomNumber = roomnumber,
                                resortLocationId
                            });
    }

    public static RoomModel? GetRoomByRoomNumber(int roomnumber, int resortLocationId)
    {
        using var connection = DatabaseInitializer.Connect();
        connection.Open();
        const string sql = @"SELECT Room_Id AS RoomId, Room_Type_Id, RoomNumber, Status, ResortLocationId
                            FROM Room 
                            WHERE RoomNumber = @roomNumber
                            AND ResortLocationId = @resortLocationId";

        RoomModel? room = connection.QueryFirstOrDefault<RoomModel>(sql, new {roomNumber = roomnumber, resortLocationId});
        return room;
    }

    public static void EditRoomTypeOfRoom(int roomnumber, int roomtypeid, int resortLocationId)
    {
        using var connection = DatabaseInitializer.Connect();
        connection.Open();

        connection.Execute("UPDATE Room SET Room_Type_id = @roomTypeId WHERE RoomNumber = @roomNumber AND ResortLocationId = @resortLocationId", 
                            new 
                            {
                                roomTypeId = roomtypeid, 
                                roomNumber = roomnumber,
                                resortLocationId
                            });
    }

    public static void EditRoomTypeInformation(RoomTypeModel roomtype)
    {
        using var connection = DatabaseInitializer.Connect();
        connection.Open();

        const string sql = @"UPDATE Room_Type 
                            SET Name = @Name, 
                            Description = @Description, 
                            Capacity = @Capacity,
                            PricePerNight = @PricePerNight,
                            BedType = @BedType
                            WHERE Room_Type_Id = @Room_Type_Id";

        connection.Execute(sql, 
        new
        {
            roomtype.Name,
            roomtype.Description,
            roomtype.Capacity,
            roomtype.PricePerNight,
            roomtype.BedType,
            roomtype.Room_Type_Id
        });
    }
}