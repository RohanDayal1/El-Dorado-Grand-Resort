public static class ActivityReservationMenu
{
    public static void Start(AccountModel account, ActivityModel activity)
    {
        var bookingLogic = new ActivityReservationLogic();
        ConsoleHelper.ShowHeader("BOOK AN ACTIVITY");

        var hotelReservations = bookingLogic.GetEligibleStays(account, activity, DateTime.Now);
        if (hotelReservations.Count == 0)
        {
            Console.WriteLine("  You need a confirmed hotel stay with an upcoming activity departure.");
            ConsoleHelper.WaitForEnter();
            return;
        }

        var hotelReservation = ChooseHotelReservation(hotelReservations);
        if (hotelReservation == null)
            return;

        var selectedDeparture = ChooseActivityDate(hotelReservation, activity);
        if (selectedDeparture == null)
            return;

        int? numberOfPeople = NumberOfPeople(
            hotelReservation,
            selectedDeparture.Value.RemainingCapacity
        );
        if (numberOfPeople == null)
            return;

        if (
            !CheckActivityBooking(
                hotelReservation,
                activity,
                selectedDeparture.Value.StartTime,
                numberOfPeople.Value
            )
        )
        {
            Console.WriteLine("  Booking abandoned. Nothing was booked.");
            ConsoleHelper.WaitForEnter();
            return;
        }

        var bookingResult = bookingLogic.ConfirmReservation(
            account,
            hotelReservation.ReservationId,
            activity.ActivityId,
            selectedDeparture.Value.StartTime.Date,
            numberOfPeople.Value,
            DateTime.Now
        );

        if (bookingResult.Errors.Count > 0 || bookingResult.Reservation == null)
        {
            ShowValidationErrors(bookingResult.Errors);
            Console.WriteLine("  Nothing was booked. Please select the activity again to try again.");
            ConsoleHelper.WaitForEnter();
            return;
        }

        ConsoleHelper.ShowHeader("ACTIVITY BOOKING CONFIRMED");
        ShowBooking(bookingResult.Reservation);
        ConsoleHelper.WaitForEnter();
    }

    private static ReservationModel? ChooseHotelReservation(
        List<ReservationModel> hotelReservations
    )
    {
        if (hotelReservations.Count == 1)
            return hotelReservations[0];

        List<string> reservationNames = new List<string>();
        foreach (ReservationModel reservation in hotelReservations)
        {
            reservationNames.Add(
                $"{reservation.ResortLocationName} | {reservation.ReservationCode} | {reservation.CheckInDate:yyyy-MM-dd} to {reservation.CheckOutDate:yyyy-MM-dd}"
            );
        }

        int choice = ConsoleHelper.SelectionMenu(
            reservationNames,
            "SELECT YOUR HOTEL STAY",
            "Choose the stay for your activity booking"
        );
        if (choice == -1 || choice == -2)
            return null;

        return hotelReservations[choice];
    }

    private static (DateTime StartTime, int RemainingCapacity)? ChooseActivityDate(
        ReservationModel hotelReservation,
        ActivityModel activity
    )
    {
        var bookingLogic = new ActivityReservationLogic();
        ConsoleHelper.ShowHeader("SELECT YOUR ACTIVITY DATE");
        Console.WriteLine($"  Hotel reservation: {hotelReservation.ReservationCode}");
        Console.WriteLine($"  Resort location:   {hotelReservation.ResortLocationName}");
        Console.WriteLine($"  Stay: {hotelReservation.CheckInDate:yyyy-MM-dd} to {hotelReservation.CheckOutDate:yyyy-MM-dd}");
        Console.WriteLine("  Activities must depart before the checkout date.");
        Console.WriteLine($"  Activity:          {activity.Name}");
        Console.WriteLine($"  Daily departure:   {activity.DepartureTime}");
        Console.WriteLine($"  Departure point:   {activity.Location}\n");

        while (true)
        {
            DateTime? activityDate = ReservationInput.ReadDate("Activity date (yyyy-MM-dd): ");
            if (activityDate == null)
                return null;

            var errors = bookingLogic.ValidateDate(
                hotelReservation,
                activity,
                activityDate.Value,
                DateTime.Now
            );
            if (errors.Count > 0)
            {
                ShowValidationErrors(errors);
                continue;
            }

            int remainingCapacity = bookingLogic.GetRemainingCapacity(activity, activityDate.Value);
            if (remainingCapacity == 0)
            {
                Console.WriteLine("  This departure is fully booked. Choose another date.");
                continue;
            }

            DateTime startTime = bookingLogic.CalculateStartTime(activity, activityDate.Value);
            return (startTime, remainingCapacity);
        }
    }

    private static int? NumberOfPeople(ReservationModel hotelReservation, int remainingCapacity)
    {
        var bookingLogic = new ActivityReservationLogic();
        ConsoleHelper.ShowHeader("NUMBER OF PEOPLE");
        Console.WriteLine($"  Your stay: {hotelReservation.Adults} adults, {hotelReservation.Children} children");
        Console.WriteLine($"  Places available: {remainingCapacity}\n");

        while (true)
        {
            int? numberOfPeople = ReservationInput.ReadInt("Number of people: ");
            if (numberOfPeople == null)
                return null;

            var errors = bookingLogic.ValidatePartySize(
                numberOfPeople.Value,
                hotelReservation.Adults,
                hotelReservation.Children,
                remainingCapacity
            );
            if (errors.Count == 0)
                return numberOfPeople;

            ShowValidationErrors(errors);
        }
    }

    private static bool CheckActivityBooking(
        ReservationModel hotelReservation,
        ActivityModel activity,
        DateTime startTime,
        int numberOfPeople
    )
    {
        ConsoleHelper.ShowHeader("REVIEW YOUR ACTIVITY BOOKING");
        Console.WriteLine($"  Hotel reservation: {hotelReservation.ReservationCode}");
        Console.WriteLine($"  Resort location:   {hotelReservation.ResortLocationName}");
        Console.WriteLine($"  Activity:          {activity.Name}");
        Console.WriteLine($"  Duration:          {activity.DurationMinutes} minutes");
        Console.WriteLine($"  Date:              {startTime:yyyy-MM-dd}");
        Console.WriteLine($"  Start time:        {startTime:HH:mm}");
        Console.WriteLine($"  Departure point:   {activity.Location}");
        Console.WriteLine($"  People:            {numberOfPeople}");
        Console.WriteLine($"  Price per person:  {activity.PricePerPerson:C}\n");

        while (true)
        {
            string? choice = ReservationInput.ReadText("Confirm booking? (y/n): ");
            if (choice == null || choice == "n")
                return false;
            if (choice == "y")
                return true;

            Console.WriteLine("  Enter y to confirm, n to abandon, or press Esc to cancel.");
        }
    }

    public static void ShowBooking(ActivityReservationModel booking)
    {
        Console.WriteLine(GetBookingDetails(booking));
    }

    private static void ShowValidationErrors(List<ActivityReservationErrors> errors)
    {
        foreach (var error in errors)
        {
            string message = error switch
            {
                ActivityReservationErrors.OutsideStay =>
                    "Choose a date during your stay, before the checkout date.",
                ActivityReservationErrors.AppointmentInPast =>
                    "The activity cannot depart in the past.",
                ActivityReservationErrors.PartySizeBelowOne => "Enter at least one person.",
                ActivityReservationErrors.PartySizeExceedsGuestCount =>
                    "The number of people cannot exceed the guests on your stay.",
                ActivityReservationErrors.InsufficientCapacity =>
                    "There are not enough places available for this group.",
                _ => "Please check your booking details.",
            };
            Console.WriteLine($"  {message}");
        }
    }

    public static string GetBookingDetails(ActivityReservationModel booking)
    {
        string details = "";
        details += $"    Booking reference: ACT-{booking.ActivityReservationId}\n";
        details += $"    Activity:          {booking.ActivityName}\n";
        details += $"    Date:              {booking.ReservationDate:yyyy-MM-dd}\n";
        details += $"    Start time:        {booking.StartTime:HH:mm}\n";
        details += $"    Departure point:   {booking.Location}\n";
        details += $"    People:            {booking.PartySize}\n";
        details += $"    Status:            {booking.Status}\n";
        return details;
    }
}
