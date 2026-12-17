public static class ResortLocationMenu
{
    public static void Start()
    {
        ResortLocationsLogic logic = new ResortLocationsLogic();

        while (true)
        {
            List<ResortLocationModel> locations = logic.GetAll();

            List<string> options = new();
            foreach (ResortLocationModel location in locations)
            {
                options.Add($"{location.Name} | {location.Address}");
            }
            options.Add("Add new location");

            int choice = ConsoleHelper.SelectionMenu(options, "RESORT LOCATIONS");

            if (choice == -1)
                return;

            if (choice == locations.Count)
                AddLocation(logic);
            else
                EditLocation(logic, locations[choice]);
        }
    }

    private static void EditLocation(ResortLocationsLogic logic, ResortLocationModel location)
    {
        List<string> options = new()
        {
            "Change name",
            "Change address",
            "Change description",
            "Change active / inactive"
        };

        string information =
            $"  Name: {location.Name}\n" +
            $"  Address: {location.Address}\n" +
            $"  Description: {location.Description}\n" +
            $"  Active: {(location.IsActive ? "Yes" : "No")}\n";

        int choice = ConsoleHelper.SelectionMenu(options, "EDIT LOCATION", information: information);

        string? input;
        switch (choice)
        {
            case 0:
                input = ReservationInput.ReadText("New name: ", true);
                if (string.IsNullOrEmpty(input)) return;
                location.Name = input;
                break;
            case 1:
                input = ReservationInput.ReadText("New address: ", true);
                if (string.IsNullOrEmpty(input)) return;
                location.Address = input;
                break;
            case 2:
                input = ReservationInput.ReadText("New description: ", true);
                if (string.IsNullOrEmpty(input)) return;
                location.Description = input;
                break;
            case 3:
                location.IsActive = !location.IsActive;
                break;
            default:
                return;
        }

        try
        {
            logic.Update(location);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  Could not save: {ex.Message}");
            ConsoleHelper.Pause();
        }
    }

    private static void AddLocation(ResortLocationsLogic logic)
    {
        ConsoleHelper.ShowHeader("ADD LOCATION");
        Console.WriteLine("  Press ESC to cancel.\n");

        string? name = ReservationInput.ReadText("Name: ", true);
        if (string.IsNullOrEmpty(name)) return;

        string? address = ReservationInput.ReadText("Address: ", true);
        if (string.IsNullOrEmpty(address)) return;

        string? description = ReservationInput.ReadText("Description: ", true);
        if (description == null) return;

        try
        {
            logic.Add(new ResortLocationModel { Name = name, Address = address, Description = description });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  Could not add: {ex.Message}");
            ConsoleHelper.Pause();
        }
    }
}
