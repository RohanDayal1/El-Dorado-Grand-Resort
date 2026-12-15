public static class StatisticsMenu
{
    public static void Start(AccountModel? account)
    {
        if (!new AdminLogic().IsAdmin(account))
        {
            ConsoleHelper.ShowHeader("ACCESS DENIED");
            Console.WriteLine("Access denied. Resort statistics are only available to administrators.");
            ConsoleHelper.WaitForEnter();
            return;
        }

        var logic = new StatisticsLogic();
        DateTime? startDate = null;
        DateTime? endDate = null;
        List<ResortLocationModel> locations = new ResortLocationsLogic().GetAll();
        List<string> locationOptions = new() { "All locations" };
        locationOptions.AddRange(locations.Select(location => location.Name));
        int locationChoice = ConsoleHelper.SelectionMenu(locationOptions, "STATISTICS LOCATION", "Choose which location to view");
        if (locationChoice < 0) return;
        int? resortLocationId = locationChoice == 0 ? null : locations[locationChoice - 1].ResortLocationId;
        string locationName = locationChoice == 0 ? "All locations" : locations[locationChoice - 1].Name;

        while (true)
        {
            ResortStatisticsModel statistics = logic.GetResortStatistics(null, startDate, endDate, resortLocationId);
            int choice = ConsoleHelper.SelectionMenu(
                new List<string>
                {
                    "Refresh statistics",
                    "Select date range",
                    "Back to admin dashboard"
                },
                "STATISTICS",
                information: FormatStatistics(statistics, locationName)
            );

            switch (choice)
            {
                case 0:
                    break;
                case 1:
                    (startDate, endDate) = AskDateRange(logic, startDate, endDate);
                    break;
                default:
                    return;
            }
        }
    }

    private static (DateTime? StartDate, DateTime? EndDate) AskDateRange(
        StatisticsLogic logic, DateTime? currentStart, DateTime? currentEnd)
    {
        ConsoleHelper.ShowHeader("STATISTICS - DATE RANGE");
        Console.Write("  Start date (yyyy-MM-dd): ");
        string startInput = Console.ReadLine() ?? string.Empty;
        Console.Write("  End date (yyyy-MM-dd): ");
        string endInput = Console.ReadLine() ?? string.Empty;

        var result = logic.ValidateDateRange(startInput, endInput);
        if (result.Error != null)
        {
            Console.WriteLine($"\n  {result.Error}");
            Console.Write("\n  Press Enter to return to the statistics...");
            Console.ReadLine();
            return (currentStart, currentEnd);
        }

        return (result.StartDate, result.EndDate);
    }

    private static string FormatStatistics(ResortStatisticsModel statistics, string locationName)
    {
        string period = statistics.StartDate == null || statistics.EndDate == null
            ? "ALL-TIME"
            : $"PERIOD {statistics.StartDate:yyyy-MM-dd} TO {statistics.EndDate:yyyy-MM-dd}";

        var lines = new List<string>
        {
            $"  LOCATION: {locationName}",
            $"  SELECTED PERIOD: {period}",
            ""
        };

        if (statistics.TotalReservations == 0
            && statistics.TotalReviews == 0
            && statistics.ConfirmedFacilityBookings == 0)
        {
            lines.Add("  No reservations, reviews or facility bookings found for this period.");
            lines.Add("");
        }

        lines.AddRange(new List<string>
        {
            $"  TODAY ({DateTime.Today:yyyy-MM-dd}) - OCCUPANCY",
            $"  Occupied rooms: {statistics.OccupiedRoomsToday}",
            $"  Available rooms: {statistics.AvailableRoomsToday}",
            $"  Occupancy: {statistics.OccupancyPercentage:F1}% ({statistics.OccupiedRoomsToday}/{statistics.ActiveRooms} active rooms)",
            $"  Guests staying: {statistics.GuestsStayingToday}",
            $"  Guests arriving: {statistics.ArrivingGuestsToday}",
            $"  Guests departing: {statistics.DepartingGuestsToday}",
            "",
            $"  {period} - RESERVATIONS AND BOOKING VALUE",
            $"  Total reservations: {statistics.TotalReservations}",
            $"  Confirmed reservations: {statistics.ConfirmedReservations}",
            $"  Cancelled reservations: {statistics.CancelledReservations}",
            $"  Cancellation rate: {statistics.CancellationPercentage:F1}%",
            $"  Registered guest accounts (all-time): {statistics.RegisteredGuests}",
            $"  Confirmed booking value: {statistics.ConfirmedBookingValue:C}",
            $"  Average confirmed booking value: {statistics.AverageConfirmedBookingValue:C}",
            "",
            $"  {period} - GUEST SATISFACTION",
            statistics.TotalReviews == 0
                ? "  Average rating: No reviews found"
                : $"  Average rating: {statistics.AverageReviewRating:F1}/5",
            $"  Total reviews: {statistics.TotalReviews}",
            "  Reviews per rating:"
        });

        foreach (RatingStatistics rating in statistics.ReviewsByRating)
            lines.Add($"    {rating.Rating}/5: {rating.ReviewCount}");

        lines.Add("");
        lines.Add($"  {period} - FACILITIES");
        lines.Add($"  Confirmed facility bookings: {statistics.ConfirmedFacilityBookings}");
        lines.Add("  Confirmed bookings per facility:");
        if (statistics.BookingsByFacility.Count == 0)
            lines.Add("    No facilities found.");
        else
            lines.AddRange(
                statistics.BookingsByFacility.Select(
                    facility => $"    {facility.FacilityName}: {facility.ConfirmedBookings}"
                )
            );

        lines.Add(
            statistics.MostBookedServiceName == null
                ? "  Most booked service: No confirmed service bookings found."
                : $"  Most booked service: {statistics.MostBookedServiceName} ({statistics.MostBookedServiceCount} bookings)"
        );

        return string.Join(Environment.NewLine, lines);
    }
}
