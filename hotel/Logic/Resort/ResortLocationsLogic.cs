public class ResortLocationsLogic
{
    public List<ResortLocationModel> GetAll(bool activeOnly = false) => ResortLocationsAccess.GetAll(activeOnly);

    public void Add(ResortLocationModel location)
    {
        if (string.IsNullOrWhiteSpace(location.Name))
            throw new ArgumentException("Location name is required.");
        ResortLocationsAccess.Add(location);
    }

    public void Update(ResortLocationModel location)
    {
        if (string.IsNullOrWhiteSpace(location.Name))
            throw new ArgumentException("Location name is required.");
        ResortLocationsAccess.Update(location);
    }
}
