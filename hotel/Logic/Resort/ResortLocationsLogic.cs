public class ResortLocationsLogic
{
    public List<ResortLocationModel> GetAll(bool activeOnly = false) => ResortLocationsAccess.GetAll(activeOnly);
    public ResortLocationModel? GetById(int resortLocationId) => ResortLocationsAccess.GetById(resortLocationId);

    public void Add(ResortLocationModel location)
    {
        if (string.IsNullOrWhiteSpace(location.Name))
            throw new ArgumentException("Location name is required.");
        ResortLocationsAccess.Add(location);
    }

    public void Update(ResortLocationModel location)
    {
        Validate(location);
        ResortLocationsAccess.Update(location);
    }

    private void Validate(ResortLocationModel location)
    {
        if (string.IsNullOrWhiteSpace(location.Name))
            throw new ArgumentException("Location name is required.");

        bool nameTaken = GetAll().Any(l =>
            l.ResortLocationId != location.ResortLocationId &&
            l.Name.Equals(location.Name, StringComparison.OrdinalIgnoreCase));
        if (nameTaken)
            throw new ArgumentException("A location with this name already exists.");
    }
}
