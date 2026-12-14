using Dapper;

public static class ActivitiesAccess
{
    public static List<ActivityModel> GetAll(int resortLocationId = 1)
    {
        using var connection = DatabaseInitializer.Connect();

        return connection
            .Query<ActivityModel>(
                @"
            SELECT Activity_Id AS ActivityId, Name, Category, Description,
                   PricePerPerson, DurationMinutes, Location, ResortLocationId
            FROM Activity
            WHERE ResortLocationId = @ResortLocationId
            ORDER BY Category, Name, Activity_Id;", new { ResortLocationId = resortLocationId }
            )
            .ToList();
    }
}
