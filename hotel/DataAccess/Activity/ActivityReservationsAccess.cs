using Dapper;

public static class ActivityReservationsAccess
{
    public static List<ActivityReservationModel> GetConfirmedByActivityAndDate(
        int activityId,
        DateTime date
    )
    {
        using var connection = DatabaseInitializer.Connect();

        return connection
            .Query<ActivityReservationModel>(
                @"
            SELECT Activity_Reservation_Id AS ActivityReservationId, Account_Id AS AccountId,
                   Reservation_Id AS ReservationId, Activity_Id AS ActivityId, ReservationDate,
                   ReservationDate || ' ' || StartTime AS StartTime,
                   ReservationDate || ' ' || EndTime AS EndTime, PartySize, Status
            FROM Activity_Reservation
            WHERE Activity_Id = @ActivityId
              AND ReservationDate = @ReservationDate
              AND Status = 'confirmed'
            ORDER BY StartTime, Activity_Reservation_Id;",
                new
                {
                    ActivityId = activityId,
                    ReservationDate = date.ToString("yyyy-MM-dd"),
                }
            )
            .ToList();
    }

    public static List<ActivityReservationModel> GetByUserId(int userId)
    {
        using var connection = DatabaseInitializer.Connect();

        return connection
            .Query<ActivityReservationModel>(
                @"
            SELECT ar.Activity_Reservation_Id AS ActivityReservationId, ar.Account_Id AS AccountId,
                   ar.Reservation_Id AS ReservationId, ar.Activity_Id AS ActivityId, ar.ReservationDate,
                   ar.ReservationDate || ' ' || ar.StartTime AS StartTime,
                   ar.ReservationDate || ' ' || ar.EndTime AS EndTime, ar.PartySize, ar.Status,
                   a.Name AS ActivityName, a.Location
            FROM Activity_Reservation ar
            JOIN Reservation r ON r.Reservation_Id = ar.Reservation_Id
            JOIN Activity a ON a.Activity_Id = ar.Activity_Id
            WHERE r.User_Id = @UserId
            ORDER BY ar.ReservationDate, ar.StartTime, ar.Activity_Reservation_Id;",
                new { UserId = userId }
            )
            .ToList();
    }

    public static List<ActivityReservationModel> GetByReservationId(int reservationId)
    {
        using var connection = DatabaseInitializer.Connect();

        return connection
            .Query<ActivityReservationModel>(
                @"
            SELECT ar.Activity_Reservation_Id AS ActivityReservationId, ar.Account_Id AS AccountId,
                   ar.Reservation_Id AS ReservationId, ar.Activity_Id AS ActivityId, ar.ReservationDate,
                   ar.ReservationDate || ' ' || ar.StartTime AS StartTime,
                   ar.ReservationDate || ' ' || ar.EndTime AS EndTime, ar.PartySize, ar.Status,
                   a.Name AS ActivityName, a.Location
            FROM Activity_Reservation ar
            JOIN Activity a ON a.Activity_Id = ar.Activity_Id
            WHERE ar.Reservation_Id = @ReservationId
            ORDER BY ar.ReservationDate, ar.StartTime, ar.Activity_Reservation_Id;",
                new { ReservationId = reservationId }
            )
            .ToList();
    }

    public static int InsertReservation(ActivityReservationModel booking)
    {
        using var connection = DatabaseInitializer.Connect();
        connection.Open();

        return connection.QuerySingle<int>(
            @"
            INSERT INTO Activity_Reservation
                (Account_Id, Reservation_Id, Activity_Id, ReservationDate,
                 StartTime, EndTime, PartySize, Status)
            VALUES
                (@AccountId, @ReservationId, @ActivityId, @ReservationDate,
                 @StartTime, @EndTime, @PartySize, @Status);
            SELECT last_insert_rowid();",
            new
            {
                booking.AccountId,
                booking.ReservationId,
                booking.ActivityId,
                ReservationDate = booking.ReservationDate.ToString("yyyy-MM-dd"),
                StartTime = booking.StartTime.ToString("HH:mm"),
                EndTime = booking.EndTime.ToString("HH:mm"),
                booking.PartySize,
                booking.Status,
            }
        );
    }
}
