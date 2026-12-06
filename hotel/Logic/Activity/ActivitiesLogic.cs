public class ActivitiesLogic
{
    public List<ActivityModel> GetActivities(AccountModel? account)
    {
        if (account == null)
            return new List<ActivityModel>();

        return ActivitiesAccess.GetAll();
    }

    public List<ActivityModel> GetActivitiesByCategory(
        List<ActivityModel> activities,
        string category
    )
    {
        return activities.Where(activity => activity.Category == category).ToList();
    }
}