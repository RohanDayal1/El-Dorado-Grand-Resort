public class FacilitiesLogic
{
    public List<FacilityModel> GetFacilities(int resortLocationId = 1)
    {
        return FacilitiesAccess.GetAll(resortLocationId);
    }

    public FacilityModel? GetFacility(int facilityId)
    {
        return FacilitiesAccess.GetById(facilityId);
    }

    public List<FacilityServiceModel> GetServices(int facilityId)
    {
        return FacilitiesAccess.GetServicesByFacilityId(facilityId);
    }

    public FacilityServiceModel? GetService(int serviceId)
    {
        return FacilitiesAccess.GetServiceById(serviceId);
    }
}
