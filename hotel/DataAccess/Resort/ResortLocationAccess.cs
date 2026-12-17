using Dapper;

public static class ResortLocationsAccess
{
    public static List<ResortLocationModel> GetAll(bool activeOnly = false)
    {
        using var connection = DatabaseInitializer.Connect();
        return connection.Query<ResortLocationModel>(@"
            SELECT ResortLocationId, Name, Description, Address, IsActive
            FROM ResortLocation
            WHERE (@ActiveOnly = 0 OR IsActive = 1)
            ORDER BY Name;", new { ActiveOnly = activeOnly }).ToList();
    }

    public static ResortLocationModel? GetById(int resortLocationId)
    {
        using var connection = DatabaseInitializer.Connect();
        return connection.QueryFirstOrDefault<ResortLocationModel>(@"
            SELECT ResortLocationId, Name, Description, Address, IsActive
            FROM ResortLocation WHERE ResortLocationId = @ResortLocationId;", new { ResortLocationId = resortLocationId });
    }

    public static void Add(ResortLocationModel location)
    {
        using var connection = DatabaseInitializer.Connect();
        connection.Execute(@"INSERT INTO ResortLocation (Name, Description, Address)
            VALUES (@Name, @Description, @Address);", location);
    }

    public static void Update(ResortLocationModel location)
    {
        using var connection = DatabaseInitializer.Connect();
        connection.Execute(@"UPDATE ResortLocation SET Name = @Name, Description = @Description, Address = @Address, IsActive = @IsActive
            WHERE ResortLocationId = @ResortLocationId;", location);
    }
}