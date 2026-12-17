public class ActivitiesLogic
{
    public List<ActivityModel> GetActivities(AccountModel? account, int resortLocationId = 1)
    {
        if (account == null)
            return new List<ActivityModel>();

        return ActivitiesAccess.GetAll(resortLocationId);
    }

    public List<ActivityModel> GetActivitiesByCategory(
        List<ActivityModel> activities,
        string category
    )
    {
        return activities.Where(activity => activity.Category == category).ToList();
    }
}