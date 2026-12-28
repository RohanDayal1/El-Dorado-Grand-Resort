public static class FacilityReservationMenu
{
    public static void Start(
        AccountModel account,
        FacilityModel facility,
        FacilityServiceModel service
    )
    {
        var bookingLogic = new FacilityReservationLogic();
        ConsoleHelper.ShowHeader("BOOK A FACILITY SERVICE");

        var hotelReservations = bookingLogic.GetFacilityReservations(account, DateTime.Now);

        if (hotelReservations.Count == 0)
        {
            Console.WriteLine("  You need a confirmed hotel stay to book a facility service.");
            ConsoleHelper.WaitForEnter();
            return;
        }

        var hotelReservation = ChooseHotelReservation(hotelReservations);
        if (hotelReservation == null)
            return;

        var selectedSlot = ChooseAppointmentTime(account, hotelReservation, service);
        if (selectedSlot == null)
            return;

        int? numberOfPeople = NumberOfPeople(
            hotelReservation,
            selectedSlot.Value.RemainingCapacity
        );

        if (numberOfPeople == null)
            return;

        if (
            !CheckFacilityBooking(
                hotelReservation,
                facility,
                service,
                selectedSlot.Value.StartTime,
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
            service.FacilityServiceId,
            selectedSlot.Value.StartTime,
            numberOfPeople.Value,
            DateTime.Now
        );

        if (bookingResult.Errors.Count > 0)
        {
            ShowValidationErrors(bookingResult.Errors);
            Console.WriteLine(
                "  Nothing was booked. Please select the service again to try again."
            );
            ConsoleHelper.WaitForEnter();
            return;
        }

        if (bookingResult.Reservation != null)
        {
            ConsoleHelper.ShowHeader("FACILITY BOOKING CONFIRMED");
            ShowBooking(bookingResult.Reservation);
            Console.WriteLine("  To modify or cancel this booking, please call reception");
            Console.WriteLine("  or visit reception during your stay.");
            ConsoleHelper.WaitForEnter();
        }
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
                $"{reservation.ReservationCode} | {reservation.CheckInDate:yyyy-MM-dd} to {reservation.CheckOutDate:yyyy-MM-dd}"
            );
        }

        int choice = ConsoleHelper.SelectionMenu(reservationNames, "SELECT YOUR HOTEL STAY", "Choose the stay for your facility booking");

        if (choice == -1 || choice == -2)
            return null;

        return hotelReservations[choice];
    }

    private static (DateTime StartTime, int RemainingCapacity)? ChooseAppointmentTime(
        AccountModel account,
        ReservationModel hotelReservation,
        FacilityServiceModel service
    )
    {
        var bookingLogic = new FacilityReservationLogic();

        while (true)
        {
            ConsoleHelper.ShowHeader("SELECT YOUR APPOINTMENT");
            Console.WriteLine($"  Hotel reservation: {hotelReservation.ReservationCode}");
            Console.WriteLine($"  Stay: {hotelReservation.CheckInDate:yyyy-MM-dd} to {hotelReservation.CheckOutDate:yyyy-MM-dd}");
            Console.WriteLine("  Appointments must take place before the checkout date.");
            Console.WriteLine($"  Service: {service.Name} | Duration: {service.DurationMinutes} minutes\n");

            DateTime? appointmentDate = ReservationInput.ReadDate("Appointment date (yyyy-MM-dd): ");

            if (appointmentDate == null)
                return null;

            var availableSlots = bookingLogic.GetAvailableStartTimes(
                account,
                hotelReservation.ReservationId,
                service.FacilityServiceId,
                appointmentDate.Value,
                DateTime.Now
            );

            if (availableSlots.Count == 0)
            {
                Console.WriteLine("  No start times are available for this date.");
                Console.WriteLine("  Choose another date during your stay, before checkout.");
                continue;
            }

            List<string> availableTimes = new List<string>();

            foreach (var slot in availableSlots)
            {
                availableTimes.Add(slot.StartTime.ToString("HH:mm"));
            }

            int choice = ConsoleHelper.SelectionMenu(availableTimes, "AVAILABLE START TIMES", $"Choose an appointment time for {appointmentDate.Value:yyyy-MM-dd}");

            if (choice == -1 || choice == -2)
                return null;

            return availableSlots[choice];
        }
    }

    private static int? NumberOfPeople(ReservationModel hotelReservation, int remainingCapacity)
    {
        var bookingLogic = new FacilityReservationLogic();
        ConsoleHelper.ShowHeader("NUMBER OF PEOPLE");

        Console.WriteLine(
            $"  Your stay: {hotelReservation.Adults} adults, {hotelReservation.Children} children"
        );
        Console.WriteLine($"  Places available: {remainingCapacity}");
        Console.WriteLine(
            "  Everyone in this booking receives the same service at the same time.\n"
        );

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

    private static bool CheckFacilityBooking(
        ReservationModel hotelReservation,
        FacilityModel facility,
        FacilityServiceModel service,
        DateTime startTime,
        int numberOfPeople
    )
    {
        var bookingLogic = new FacilityReservationLogic();
        decimal totalCost = bookingLogic.CalculateTotalCost(service, numberOfPeople);
        ConsoleHelper.ShowHeader("REVIEW YOUR FACILITY BOOKING");
        Console.WriteLine($"  Hotel reservation: {hotelReservation.ReservationCode}");
        Console.WriteLine($"  Facility:          {facility.Name}");
        Console.WriteLine($"  Service:           {service.Name}");
        Console.WriteLine($"  Duration:          {service.DurationMinutes} minutes");
        Console.WriteLine($"  Date:              {startTime:yyyy-MM-dd}");
        Console.WriteLine($"  Start time:        {startTime:HH:mm}");
        Console.WriteLine($"  People:            {numberOfPeople}");
        Console.WriteLine($"  Price per person:  {service.PricePerPerson:C}");
        Console.WriteLine($"  Total cost:        {totalCost:C}\n");

        while (true)
        {
            string? choice = ReservationInput.ReadText("Confirm booking? (y/n): ");

            if (choice == null || choice == "n")
                return false;

            if (choice == "y")
                return true;

            Console.WriteLine("  Enter y to confirm, n to abandon, or q to cancel.");
        }
    }

    public static void ShowBooking(FacilityReservationModel booking)
    {
        Console.WriteLine($"    Booking reference: FAC-{booking.FacilityReservationId}");
        Console.WriteLine($"    Facility:          {booking.FacilityName}");
        Console.WriteLine($"    Service:            {booking.ServiceName}");
        Console.WriteLine($"    Date:              {booking.ReservationDate:yyyy-MM-dd}");
        Console.WriteLine($"    Start time:        {booking.StartTime:HH:mm}");
        Console.WriteLine($"    People:            {booking.PartySize}");
        Console.WriteLine($"    Total cost:        {booking.TotalCost:C}");
        Console.WriteLine($"    Status:            {booking.Status}\n");
    }

    private static void ShowValidationErrors(List<FacilityReservationErrors> errors)
    {
        foreach (var error in errors)
        {
            string message = error switch
            {
                FacilityReservationErrors.AppointmentInPast =>
                    "The appointment cannot start in the past.",
                FacilityReservationErrors.FacilityNotInReservationLocation =>
                    "This facility does not belong to the resort location of your stay.",
                FacilityReservationErrors.PartySizeBelowOne => "Enter at least one person.",
                FacilityReservationErrors.PartySizeExceedsGuestCount =>
                    "The number of people cannot exceed the guests on your stay.",
                FacilityReservationErrors.InsufficientCapacity =>
                    "There are not enough places available for this group.",
                _ => "Please check your booking details.",
            };

            Console.WriteLine($"  {message}");
        }
    }

    public static string GetBookingDetails(FacilityReservationModel booking)
    {
        string details = "";

        details += $"    Booking reference: FAC-{booking.FacilityReservationId}\n";
        details += $"    Facility:          {booking.FacilityName}\n";
        details += $"    Service:           {booking.ServiceName}\n";
        details += $"    Date:              {booking.ReservationDate:yyyy-MM-dd}\n";
        details += $"    Start time:        {booking.StartTime:HH:mm}\n";
        details += $"    People:            {booking.PartySize}\n";
        details += $"    Total cost:        {booking.TotalCost:C}\n";
        details += $"    Status:            {booking.Status}\n";

        return details;
    }

    public static void ShowBookings(AccountModel account, ReservationModel reservation)
    {
        while (true)
        {
            List<FacilityReservationModel> facilityBookings =
                new FacilityReservationLogic().GetByUserId(account.UserId);

            List<FacilityReservationModel> bookingsForStay = facilityBookings
                    .Where(booking => booking.ReservationId == reservation.ReservationId)
                    .ToList();

            if (bookingsForStay.Count == 0)
            {
                Console.WriteLine("You have no facility bookings for this reservation.");
                ConsoleHelper.Pause();
                return;
            }

            List<string> bookingOptions = [];
            foreach (var booking in bookingsForStay)
            {
                bookingOptions.Add($"FAC-{booking.FacilityReservationId} | {booking.FacilityName} - {booking.ServiceName} | {booking.ReservationDate:yyyy-MM-dd} {booking.StartTime:HH:mm} | {booking.PartySize} people | {booking.Status}");
            }

            int selectFacilityBooking = ConsoleHelper.SelectionMenu(bookingOptions, "FACILITY BOOKINGS");
            if (selectFacilityBooking == -1 || selectFacilityBooking == -2)
                return;

            FacilityReservationModel selectedFacilityBooking = bookingsForStay[selectFacilityBooking];

            string facilityBookingDetails = GetBookingDetails(selectedFacilityBooking);
            List<string> manageOptions = new()
            {
                "Modify facility booking",
                "Cancel facility booking"
            };

            int manageChoice = ConsoleHelper.SelectionMenu(manageOptions, "FACILITY BOOKING DETAILS", null, null, facilityBookingDetails);
            if (manageChoice == -1 || manageChoice == -2)
                continue;

            switch (manageChoice)
            {
                case 0:
                    ShowModifyBooking(account, selectedFacilityBooking);
                    break;
                case 1:
                    ShowCancelBooking(selectedFacilityBooking);
                    break;
            }
        }
    }

    public static void ShowModifyBooking(AccountModel account, FacilityReservationModel booking)
    {
        ReservationModel? hotelReservation = new ReservationLogic().GetReservationById(booking.ReservationId);
        FacilityServiceModel? facilityService = new FacilitiesLogic().GetService(booking.FacilityServiceId);
        FacilityModel? facility = new FacilitiesLogic().GetFacility(booking.FacilityId);

        if (hotelReservation == null || facilityService == null || facility == null)
        {
            Console.WriteLine("This booking could not be loaded");
            ConsoleHelper.Pause();
            return;
        }

        List<FacilityReservationErrors> manageErrors = FacilityReservationValidator.ValidateManageBooking(booking, 
            hotelReservation, DateTime.Now);

        if (manageErrors.Count > 0)
        {
            switch (manageErrors[0])
            {
                case FacilityReservationErrors.HotelReservationCancelled:
                    Console.WriteLine("The hotel reservation for this booking is cancelled.");
                    ConsoleHelper.Pause();
                    return;
                
                case FacilityReservationErrors.BookingAlreadyCancelled:
                    Console.WriteLine("This booking is cancelled and cannot be modified.");
                    ConsoleHelper.Pause();
                    return;

                case FacilityReservationErrors.StartTimePassed:
                    Console.WriteLine("This booking has already started and can no longer be changed.");
                    ConsoleHelper.Pause();
                    return;
            }
        }

        var selectedTime = ChooseAppointmentTime(account, hotelReservation, facilityService);
        if (selectedTime == null)
            return;

        int? totalPeople = NumberOfPeople(hotelReservation, selectedTime.Value.RemainingCapacity);
        if (totalPeople == null)
            return;

        if (!CheckFacilityBooking(hotelReservation, facility, facilityService, selectedTime.Value.StartTime, 
            totalPeople.Value))
        {
            Console.WriteLine("  Changes abandoned.");
            ConsoleHelper.Pause();
            return;
        }

        List<FacilityReservationErrors> errors = new FacilityReservationLogic().ModifyBooking(account,
            booking.FacilityReservationId, selectedTime.Value.StartTime, totalPeople.Value);
        
        if (errors.Count == 0)
        {
            Console.WriteLine("  Facility booking updated.");
            ConsoleHelper.Pause();
            return;
        }
        ShowValidationErrors(errors);
        ConsoleHelper.Pause();
    }

    public static void ShowCancelBooking(FacilityReservationModel booking)
    {
        ConsoleHelper.ShowHeader("CANCEL FACILITY BOOKING");
        Console.WriteLine($"  Booking reference: FAC-{booking.FacilityReservationId}");
        Console.WriteLine($"  Facility:          {booking.FacilityName}");
        Console.WriteLine($"  Service:           {booking.ServiceName}");
        Console.WriteLine($"  Date:              {booking.ReservationDate:yyyy-MM-dd}");
        Console.WriteLine($"  Start time:        {booking.StartTime:HH:mm}");
        Console.WriteLine();
        Console.WriteLine("============================================================");
        Console.WriteLine();

        string? choice = ReservationInput.ReadText("Are you sure you want to cancel? (y/n): ");
        if (choice != "y")
        {
            Console.WriteLine();
            Console.WriteLine("  Cancellation process stopped.");
            ConsoleHelper.Pause();
            return;
        }

        List<FacilityReservationErrors> errors = new FacilityReservationLogic().CancelBooking(booking.FacilityReservationId);
        if (errors.Count == 0)
        {
            Console.WriteLine("  Booking cancelled");
            ConsoleHelper.Pause();
            return;
        }

        foreach (var error in errors)
        {
            string errorMessage = error switch
                                        {
                                            FacilityReservationErrors.HotelReservationCancelled => "Hotel's reservation is cancelled and cannot modify or cancel this booking",
                                            FacilityReservationErrors.BookingAlreadyCancelled => "This booking is already cancelled",
                                            FacilityReservationErrors.StartTimePassed => "The start time for this booking has already passed and cannot cancel",
                                            _ => "Please check your input and try again."
                                        };
            Console.WriteLine(errorMessage);
        }
        ConsoleHelper.Pause();
    }
}
