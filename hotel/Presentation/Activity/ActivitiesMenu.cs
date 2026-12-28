public static class ActivitiesMenu
{
    public static void Start(AccountModel? account = null)
    {
        if (account == null)
        {
            ConsoleHelper.ShowHeader("ACTIVITIES");
            Console.WriteLine("  Please log in from the home menu to view and book activities.");
            ConsoleHelper.WaitForEnter();
            return;
        }

        var locations = new ResortLocationsLogic().GetAll(true);
        if (locations.Count == 0) return;
        int locationChoice = ConsoleHelper.SelectionMenu(locations.Select(location => $"{location.Name} | {location.Address}").ToList(), "CHOOSE RESORT LOCATION", "Choose a location to view its activities");
        if (locationChoice < 0 || locationChoice >= locations.Count) return;
        var activitiesLogic = new ActivitiesLogic();

        var activities = activitiesLogic.GetActivities(account, locations[locationChoice].ResortLocationId);
        if (activities.Count == 0)
        {
            ConsoleHelper.ShowHeader("ACTIVITIES");
            Console.WriteLine("  There are currently no activities available.");
            Console.WriteLine("  Please contact reception for more information.");
            ConsoleHelper.WaitForEnter();
            return;
        }

        List<string> categories = activities.Select(activity => activity.Category).Distinct().ToList();

        while (true)
        {
            int choice = ConsoleHelper.SelectionMenu(categories, "ACTIVITIES", "Choose a category");
            if (choice == -1 || choice == -2)
                return;

            string category = categories[choice];
            var categoryActivities = activitiesLogic.GetActivitiesByCategory(activities, category);
            ShowActivities(account, category, categoryActivities);
        }
    }

    private static void ShowActivities(
        AccountModel account,
        string category,
        List<ActivityModel> activities
    )
    {
        List<string> activityNames = new List<string>();
        foreach (ActivityModel activity in activities)
        {
            activityNames.Add(activity.Name);
        }

        while (true)
        {
            int choice = ConsoleHelper.SelectionMenu(activityNames, category.ToUpper(), "Choose an activity");
            if (choice == -1 || choice == -2)
                return;

            ActivityModel selectedActivity = activities[choice];
            int action = ConsoleHelper.SelectionMenu(
                new List<string> { "Book this activity" },
                selectedActivity.Name.ToUpper(),
                "Choose to book, or press Esc to return to the activities",
                information: GetActivityDetails(selectedActivity)
            );
            if (action == -1 || action == -2)
                continue;

            ActivityReservationMenu.Start(account, selectedActivity);
        }
    }

    private static string GetActivityDetails(ActivityModel activity)
    {
        string description = activity.Description.Replace(". ", $".{Environment.NewLine}{Environment.NewLine}  ");
        return $"  {description}\n\n"
            + $"  Price per person:  {activity.PricePerPerson:C}\n"
            + $"  Duration:          {activity.DurationMinutes} minutes\n"
            + $"  Departure point:   {activity.Location}\n"
            + $"  Daily departure:   {activity.DepartureTime}\n";
    }
}
