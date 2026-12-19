public static class ReservationPresentation
{
    private const string Border = "============================================================";

    public static void ShowReservations(AccountModel account)
    {
        List<ReservationModel> reservations = new ReservationLogic()
            .GetByUserId(account.UserId)
            .ToList();

        List<FacilityReservationModel> facilityBookings =
            new FacilityReservationLogic().GetByUserId(account.UserId);

        if (reservations.Count == 0)
        {
            ConsoleHelper.ShowHeader("YOUR RESERVATIONS");
            Console.WriteLine("No reservations were found for your account.");
            ConsoleHelper.WaitForEnter();
            return;
        }

        while (true)
        {
            List<string> options = new();

            int counter = 1;

            foreach (ReservationModel reservation in reservations)
            {
                options.Add($"[{counter}] |  {reservation.ResortLocationName} | {reservation.ReservationCode}, {reservation.CheckInDate:yyyy-MM-dd} - {reservation.CheckOutDate:yyyy-MM-dd} | {reservation.Status}");
                counter++;
            }

            int num = ConsoleHelper.SelectionMenu(options, $"RESERVATIONS FOR {(account.FirstName + " " + account.LastName).ToUpper()}", "Select a reservation to view its details");

            if (num == -1 || num == -2)
                return;

            ReservationModel selectedReservation = reservations[num];

            string reservationDetails =
                $"    Resort: {selectedReservation.ResortLocationName}\n" +
                $"    Reservation code: {selectedReservation.ReservationCode}\n" +
                $"    Check-in:         {selectedReservation.CheckInDate:yyyy-MM-dd}\n" +
                $"    Check-out:        {selectedReservation.CheckOutDate:yyyy-MM-dd}\n" +
                $"    Status:           {selectedReservation.Status}\n" +
                $"    Length of stay:   {(selectedReservation.CheckOutDate - selectedReservation.CheckInDate).Days} nights\n" +
                $"    Adults:           {selectedReservation.Adults}\n" +
                $"    Children:         {selectedReservation.Children}\n" +
                $"    Total:            {selectedReservation.TotalCost}\n";

            // List<FacilityReservationModel> bookingsForStay = facilityBookings
            //     .Where(booking => booking.ReservationId == selectedReservation.ReservationId)
            //     .ToList();

            // if (bookingsForStay.Count > 0)
            // {
            //     reservationDetails += "\n    FACILITY BOOKINGS:\n";

            //     foreach (FacilityReservationModel booking in bookingsForStay)
            //     {
            //         reservationDetails += FacilityReservationMenu.GetBookingDetails(booking);
            //     }
            // }

            ReviewModel? review = new ReviewLogic().GetByReservationId(selectedReservation.ReservationId);
            int action = ConsoleHelper.SelectionMenu(new List<string>
            {
                "Modify reservation",
                "Cancel reservation",
                review == null ? "Leave a review" : "View my review",
                "Facility bookings"
            }, "RESERVATION DETAILS", "Choose what you want to do", null, reservationDetails);

            if (action == -1)
                continue;

            if (action == -2)
                return;

            if (action == 0)
            {
                ModifyReservation(selectedReservation);
            }
            else if (action == 1)
            {
                ReservationCancellationMenu.CancelReservation(selectedReservation);

                ReservationLogic reservationLogic = new();
                reservations = reservationLogic.GetByUserId(account.UserId).ToList();

                if (reservations.Count == 0)
                {
                    Console.Clear();
                    ConsoleHelper.ShowHeader("YOUR RESERVATIONS");
                    Console.WriteLine("You have no reservations.");
                    ConsoleHelper.WaitForEnter();
                    return;
                }
            }
            else if (action == 2)
            {
                ReviewMenu.Start(selectedReservation);
            }
            else if (action == 3)
            {
                ShowBookings(account, selectedReservation);
            }
        }
    }


    private static void ModifyReservation(ReservationModel reservation)
    {
        ReservationLogic logic = new ReservationLogic();

        Console.WriteLine($"  Current check-out: {reservation.CheckOutDate:yyyy-MM-dd}");
        DateTime? newCheckOutDate = ReservationInput.ReadDate("New check-out date: ");

        if (newCheckOutDate == null)
            return;

        if (!logic.CanShortenReservation(reservation, newCheckOutDate.Value))
        {
            Console.WriteLine("  You can only shorten your stay.");
            ConsoleHelper.WaitForEnter();
            return;
        }

        List<ReservationRoomModel> currentRooms = logic.GetRooms(reservation.ReservationId);

        RoomSelectionModel? selection = RoomSelectionMenu.SelectRooms(reservation.CheckInDate,newCheckOutDate.Value,reservation.Adults,reservation.Children,null,reservation.ReservationId,currentRooms,reservation.ResortLocationId);

        if (selection == null)
            return;

        List<RoomTypeModel> selectedTypes = logic.GetSelectedRoomTypes(selection.SelectedRooms, selection.AvailableRooms, selection.RoomTypes);

        decimal newTotalCost = logic.CalculateTotalCost(reservation.CheckInDate, newCheckOutDate.Value, selectedTypes);
        int points = new LoyaltyLogic().LimitPointsToCost(reservation.PointsUsed, newTotalCost);
        decimal discount = new LoyaltyLogic().CalculatePointsDiscount(points);

        ConsoleHelper.ShowHeader("REVIEW CHANGES");
        Console.WriteLine($"  New check-out: {newCheckOutDate.Value:yyyy-MM-dd}");
        Console.WriteLine($"  Point used:    {points} (-{discount:C})");
        Console.WriteLine($"  New total:     {newTotalCost - discount:C}");

        RoomSelectionMenu.ShowSelectedRooms(selection.SelectedRooms, selection.AvailableRooms, selection.RoomTypes, reservation.CheckInDate, newCheckOutDate.Value);

        string? confirm = ReservationInput.ReadText("Save these changes? (y/n): ");

        if (confirm?.ToLower() != "y")
        {
            Console.WriteLine("  Changes cancelled.");
            ConsoleHelper.WaitForEnter();
            return;
        }

        reservation.CheckOutDate = newCheckOutDate.Value;

        logic.UpdateReservation(reservation,selection.SelectedRooms,selection.AvailableRooms,selection.RoomTypes);

        Console.WriteLine("  Reservation successfully updated.");

        ConsoleHelper.WaitForEnter();
    }

    public static void ShowBookings(AccountModel account, ReservationModel reservation)
    {
        while (true)
        {
            string reservationDetails =
                $"    Resort: {reservation.ResortLocationName}\n" +
                $"    Reservation code: {reservation.ReservationCode}\n" +
                $"    Check-in:         {reservation.CheckInDate:yyyy-MM-dd}\n" +
                $"    Check-out:        {reservation.CheckOutDate:yyyy-MM-dd}\n" +
                $"    Status:           {reservation.Status}\n" +
                $"    Length of stay:   {(reservation.CheckOutDate - reservation.CheckInDate).Days} nights\n" +
                $"    Adults:           {reservation.Adults}\n" +
                $"    Children:         {reservation.Children}\n" +
                $"    Total:            {reservation.TotalCost}\n";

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

            string facilityBookingDetails = FacilityReservationMenu.GetBookingDetails(selectedFacilityBooking);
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
                    Console.WriteLine("To do: modify facility booking");
                    ConsoleHelper.Pause();
                    break;
                case 1:
                    ShowCancelBooking(selectedFacilityBooking);
                    break;
            }
        }
    }

    public static void ModifyFacilityBookings(FacilityReservationModel booking)
    {
        
    }

    public static void ShowCancelBooking(FacilityReservationModel booking)
    {
        ConsoleHelper.ShowHeader("CANCEL FACILITY BOOKING");
        Console.WriteLine($"  Booking reference: {booking.FacilityReservationId}");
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
