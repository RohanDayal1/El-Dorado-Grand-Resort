using Dapper;

public static class ActivitiesAccess
{
    public static List<ActivityModel> GetAll()
    {
        using var connection = DatabaseInitializer.Connect();

        return connection
            .Query<ActivityModel>(
                @"
            SELECT Activity_Id AS ActivityId, Name, Category, Description,
                   PricePerPerson, DurationMinutes, Capacity, OpeningHours AS DepartureTime, Location
            FROM Activity
            ORDER BY Category, Name, Activity_Id;"
            )
            .ToList();
    }

    public static ActivityModel? GetById(int activityId)
    {
        using var connection = DatabaseInitializer.Connect();

        return connection.QueryFirstOrDefault<ActivityModel>(
            @"
            SELECT Activity_Id AS ActivityId, Name, Category, Description,
                   PricePerPerson, DurationMinutes, Capacity, OpeningHours AS DepartureTime, Location
            FROM Activity
            WHERE Activity_Id = @ActivityId;",
            new { ActivityId = activityId }
        );
    }
}
