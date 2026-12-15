public static class ActivitiesMenu
{
    public static void Start(AccountModel? account = null)
    {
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
            ShowActivities(category, categoryActivities);
        }
    }

    private static void ShowActivities(string category, List<ActivityModel> activities)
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
            ConsoleHelper.ShowHeader(selectedActivity.Name.ToUpper());
            ShowActivityDetails(selectedActivity);
            ConsoleHelper.Pause("  Press any key to return to the activities...");
        }
    }

    private static void ShowActivityDetails(ActivityModel activity)
    {
        string description = activity.Description.Replace(". ", $".{Environment.NewLine}{Environment.NewLine}  ");
        Console.WriteLine($"  {description}");
        Console.WriteLine();

        Console.WriteLine($"  Price per person:  €{activity.PricePerPerson}");
        Console.WriteLine($"  Duration:          {activity.DurationMinutes} minutes");
        Console.WriteLine($"  Departure point:   {activity.Location}");
        Console.WriteLine();
        Console.WriteLine("  Ready to explore? Contact reception or call the hotel");
        Console.WriteLine("  to reserve your place!");
    }
}
