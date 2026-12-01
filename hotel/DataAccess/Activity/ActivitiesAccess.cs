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
                   PricePerPerson, DurationMinutes, Location
            FROM Activity
            ORDER BY Category, Name, Activity_Id;"
            )
            .ToList();
    }
}
