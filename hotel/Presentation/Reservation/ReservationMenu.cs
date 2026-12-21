public static class ReservationMenu
{
    private const string Border = "============================================================";

    public static void Start(AccountModel? account = null)
    {
        ConsoleHelper.ShowHeader("MAKE A RESERVATION");
        DateTime today = DateTime.Today;
        var logic = new ReservationLogic();
        var roomsLogic = new RoomsLogic();

        ResortLocationModel? selectedLocation = SelectResortLocation();
        if (selectedLocation == null)
            return;

        Console.WriteLine($"\n  Selected resort: {selectedLocation.Name}");
        Console.WriteLine($"  Address: {selectedLocation.Address}");
        Console.WriteLine();

        var dates = ReadStayDates(today);
        if (dates == null)
            return;

        var counts = ReadGuestCounts();
        if (counts == null)
            return;

        RoomSelectionModel? selection;
        try
        {
            var types = roomsLogic.GetRoomTypes(selectedLocation.ResortLocationId);
            string? preference = ReadBedPreference(types);
            if (preference == null)
                return;

            selection = RoomSelectionMenu.SelectRooms(
                dates.Value.CheckInDate,
                dates.Value.CheckOutDate,
                counts.Value.Adults,
                counts.Value.Children,
                preference,
                resortLocationId: selectedLocation.ResortLocationId
            );
        }
        catch (Exception)
        {
            Console.WriteLine(
                "Rooms could not be loaded. Please try again later. Nothing was booked."
            );
            ConsoleHelper.WaitForEnter();
            return;
        }

        if (selection == null)
            return;

        UserModel? user;
        if (account == null)
        {
            user = GuestDetailsMenu.ReadGuestDetails(today);
        }
        else
        {
            try
            {
                user = new AccountsLogic().GetGuestDetails(account);
            }
            catch (Exception)
            {
                user = null;
            }

            if (user == null)
            {
                Console.WriteLine(
                    "Your saved guest details could not be loaded. Please sign in again."
                );
                ConsoleHelper.WaitForEnter();
                return;
            }
        }

        if (user == null)
            return;

        var rooms = selection;
        var errors = logic.ValidateSelectedRoomData(
            rooms.SelectedRooms,
            rooms.AvailableRooms,
            rooms.RoomTypes
        );

        if (errors.Count > 0)
        {
            foreach (var error in errors)
                Console.WriteLine($"  {GetRoomSelectionMessage(error)}");

            ConsoleHelper.WaitForEnter();
            return;
        }

        var selectedTypes = logic.GetSelectedRoomTypes(
            rooms.SelectedRooms, rooms.AvailableRooms, rooms.RoomTypes);

        decimal cost = logic.CalculateTotalCost(
            dates.Value.CheckInDate, dates.Value.CheckOutDate, selectedTypes);


        DiscountCodeModel? discountCode = null;
        while (true)
        {
            Console.WriteLine();
            Console.Write("  Do you have a discount code? (press Enter to skip): ");
            string? enteredCode = Console.ReadLine()?.Trim().ToUpper();
            if (string.IsNullOrWhiteSpace(enteredCode))
            {
                break;
            }
            List<DiscountCodeErrors> discountErrors = new DiscountCodeLogic().ValidateCodeForBooking(enteredCode);
            if (discountErrors.Count == 0)
            {
                DiscountCodeModel? doesCodeExist = new DiscountCodeLogic().GetDiscountCode(enteredCode);
                discountCode = doesCodeExist;
                Console.WriteLine($"  Code accepted: {doesCodeExist!.Percentage}% off");
                break;
            }
            foreach (var error in discountErrors)
            {
                string errorMessage = error switch
                                            {
                                                DiscountCodeErrors.CodeDoesNotExist  => "The code doesn't exist. Check the spelling and try again",
                                                DiscountCodeErrors.CodeIsExpired => "The code expired",
                                                DiscountCodeErrors.CodeIsDeactivated => "The code is no longer valid",
                                                _ => "Please check your input and try again."
                                            };
                Console.WriteLine(errorMessage);
            }
        }

        if (discountCode != null)
        {
            cost = cost - new DiscountCodeLogic().CalculateCodeDiscount(cost, discountCode.Percentage);
        }

        int pointsToUse = 0;
        if (account != null)
        {
            var loyalty = new LoyaltyLogic();
            var userReservations = loyalty.GetReservationsForUser(account.UserId);
            int balance = loyalty.GetPointBalance(userReservations, today);
            
            if (balance > 0)
            {
                Console.WriteLine();
                Console.WriteLine($"  Current point balance: {balance} ({balance / 10m:C})");
                while (true)
                {
                    int? amount = ReservationInput.ReadInt("How many points do you want to use? (0 for none): ");
                    if (amount == null)
                    {
                        break;
                    }

                    var pointErrors = LoyaltyPointValidator.ValidatePointsToUse(amount.Value, balance, cost);
                    if (pointErrors.Count > 0)
                    {
                        foreach (var error in pointErrors)
                        {
                            string errorMessage = error switch
                                                        {
                                                            LoyaltyErrors.NegativePoints => "Negative points, please try again",
                                                            LoyaltyErrors.NotEnoughPoints => "You don't have enough points",
                                                            LoyaltyErrors.PointsExceedTotalCost => "Points exceed total cost",
                                                            _ => "Please check your input and try again."
                                                        };
                            Console.WriteLine(errorMessage);
                        }
                        ConsoleHelper.Pause();
                        continue;
                    }
                    pointsToUse = amount.Value;
                    break;
                }
            }
        }
        decimal discount = new LoyaltyLogic().CalculatePointsDiscount(pointsToUse);
        

        var draft = new ReservationModel
        {
            CheckInDate = dates.Value.CheckInDate,
            CheckOutDate = dates.Value.CheckOutDate,
            Adults = counts.Value.Adults,
            Children = counts.Value.Children,
            TotalCost = cost - discount,
            PointsUsed = pointsToUse,
            DiscountCodeUsed = discountCode?.DiscountCode,
            DiscountPercentage = discountCode?.Percentage ?? 0,

            ResortLocationId = selectedLocation.ResortLocationId,
            ResortLocationName = selectedLocation.Name
        };
        if (!ShowReview(user, draft, rooms.SelectedRooms, rooms.AvailableRooms, rooms.RoomTypes))
        {
            Console.WriteLine("  Reservation abandoned. Nothing was booked.");
            ConsoleHelper.WaitForEnter();
            return;
        }

        ReservationModel confirmed;
        try
        {
            confirmed =
                account == null
                    ? logic.ConfirmGuestReservation(
                        user,
                        draft.CheckInDate,
                        draft.CheckOutDate,
                        draft.Adults,
                        draft.Children,
                        rooms.SelectedRooms,
                        today,
                        draft.DiscountCodeUsed,
                        selectedLocation.ResortLocationId
                    )
                    : logic.ConfirmAccountReservation(
                        account,
                        draft.CheckInDate,
                        draft.CheckOutDate,
                        draft.Adults,
                        draft.Children,
                        rooms.SelectedRooms,
                        today,
                        draft.PointsUsed,
                        draft.DiscountCodeUsed,
                        selectedLocation.ResortLocationId
                    );
        }
        catch (Exception)
        {
            Console.WriteLine("  The reservation could not be completed. Nothing was booked.");
            ConsoleHelper.WaitForEnter();
            return;
        }

        confirmed.ResortLocationName = selectedLocation.Name;
        ShowConfirmation(confirmed, user.Email);
    }

    private static ResortLocationModel? SelectResortLocation()
    {
        List<ResortLocationModel> locations = new ResortLocationsLogic().GetAll(true);
        if (locations.Count == 0)
        {
            Console.WriteLine("  No resort locations are currently available.");
            ConsoleHelper.WaitForEnter();
            return null;
        }

        List<string> options = locations.Select(location => $"{location.Name} | {location.Address}").ToList();
        int choice = ConsoleHelper.SelectionMenu(options, "CHOOSE A RESORT LOCATION", "Select the location for your stay");
        if (choice < 0 || choice >= locations.Count)
            return null;
        return locations[choice];
    }

    private static (DateTime CheckInDate, DateTime CheckOutDate)? ReadStayDates(DateTime today)
    {
        var logic = new ReservationLogic();

        while (true)
        {
            DateTime? checkIn = ReservationInput.ReadDate("Check-in (yyyy-MM-dd): ");
            if (checkIn == null)
                return null;

            DateTime? checkOut = ReservationInput.ReadDate("Check-out (yyyy-MM-dd): ");
            if (checkOut == null)
                return null;

            var errors = logic.ValidateDates(checkIn.Value, checkOut.Value, today);
            if (errors.Count == 0)
                return (checkIn.Value, checkOut.Value);

            ShowDateErrors(errors);
        }
    }

    private static (int Adults, int Children)? ReadGuestCounts()
    {
        ConsoleHelper.ShowHeader("NUMBER OF GUESTS");
        var logic = new ReservationLogic();

        while (true)
        {
            var adults = ReservationInput.ReadInt("Number of adults: ");
            if (adults == null)
                return null;

            var children = ReservationInput.ReadInt("Number of children: ");
            if (children == null)
                return null;

            var errors = logic.ValidateGuestCounts(adults.Value, children.Value);
            if (errors.Count == 0)
                return (adults.Value, children.Value);

            ShowGuestCountErrors(errors);
        }
    }

    private static string? ReadBedPreference(List<RoomTypeModel> roomTypes)
    {
        ConsoleHelper.ShowHeader("BED PREFERENCE");

        var beds = roomTypes
            .Where(type => !string.IsNullOrWhiteSpace(type.BedType))
            .Select(type => type.BedType)
            .Distinct()
            .ToList();

        List<string> options = new List<string>(beds);
        options.Add("No preference");

        int choice = ConsoleHelper.SelectionMenu(options, "BED PREFERENCE", "Choose a bed preference", true);

        if (choice == -1 || choice == -2)
            return null;

        if (choice == beds.Count)
            return "";

        return beds[choice];
    }

    private static bool ShowReview(
        UserModel user,
        ReservationModel reservation,
        List<ReservationRoomModel> selectedRooms,
        List<RoomModel> availableRooms,
        List<RoomTypeModel> roomTypes
    )
    {
        ConsoleHelper.ClearScreen();
        Console.WriteLine(Border);
        Console.WriteLine("  EL DORADO GRAND RESORT  |  REVIEW YOUR RESERVATION");
        Console.WriteLine(Border);

        Console.WriteLine($"  Resort:        {reservation.ResortLocationName}");
        Console.WriteLine($"  Guest:         {user.FirstName} {user.LastName}");
        Console.WriteLine($"  Email:         {user.Email}");
        Console.WriteLine($"  Phone:         {user.Phone}");
        Console.WriteLine($"  Date of birth: {user.DateOfBirth:yyyy-MM-dd}");
        Console.WriteLine($"  Check-in:      {reservation.CheckInDate:yyyy-MM-dd}");
        Console.WriteLine($"  Check-out:     {reservation.CheckOutDate:yyyy-MM-dd}");
        Console.WriteLine($"  Nights:        {(reservation.CheckOutDate - reservation.CheckInDate).Days}");
        Console.WriteLine($"  Party:         {reservation.Adults} adults, {reservation.Children} children");

        Console.WriteLine();
        RoomSelectionMenu.ShowSelectedRooms(selectedRooms, availableRooms, roomTypes, reservation.CheckInDate, reservation.CheckOutDate);

        decimal pointsDiscount = new LoyaltyLogic().CalculatePointsDiscount(reservation.PointsUsed);
        decimal totalBeforePointDiscount = reservation.TotalCost + pointsDiscount;
        decimal originalTotal = totalBeforePointDiscount / (1 - reservation.DiscountPercentage / 100m);
        decimal codeDiscount = new DiscountCodeLogic().CalculateCodeDiscount(originalTotal, reservation.DiscountPercentage);

        if (reservation.DiscountCodeUsed != null || reservation.PointsUsed > 0)
        {
            Console.WriteLine();
            Console.WriteLine($"  {"Original total:",-22}{originalTotal,10:C}");

            if (reservation.DiscountCodeUsed != null)
            {
                string codeLabel = $"Code {reservation.DiscountCodeUsed} ({reservation.DiscountPercentage}%):";
                string codeAmount = "-" + codeDiscount.ToString("C");
                Console.WriteLine($"  {codeLabel,-22}{codeAmount,10}");
            }

            if (reservation.PointsUsed > 0)
            {
                string pointsLabel = $"Points used: {reservation.PointsUsed}";
                string pointsAmount = "-" + pointsDiscount.ToString("C");
                Console.WriteLine($"  {pointsLabel,-22}{pointsAmount,10}");
            }

            Console.WriteLine(new string('-', 34));
            Console.WriteLine($"  {"New total:",-22}{reservation.TotalCost,10:C}");
        }
        else
        {
            Console.WriteLine($"\n  Total: {reservation.TotalCost:C}");
        }

        while (true)
        {
            string? choice = ReservationInput.ReadText("\n  Confirm reservation? (Y/N): ");

            if (choice == "y")
                return true;

            if (choice == "n" || choice == null)
                return false;

            Console.WriteLine("  Please enter Y or N.");
        }
    }


    private static void ShowConfirmation(ReservationModel reservation, string email)
    {
        ConsoleHelper.ClearScreen();
        Console.WriteLine(Border);
        Console.WriteLine("  EL DORADO GRAND RESORT  |  RESERVATION CONFIRMED");
        Console.WriteLine(Border);
        Console.WriteLine($"\n  Reservation code: {reservation.ReservationCode}");
        Console.WriteLine($"  Email:            {email}");
        Console.WriteLine($"  Check-in:         {reservation.CheckInDate:yyyy-MM-dd}");
        Console.WriteLine($"  Check-out:        {reservation.CheckOutDate:yyyy-MM-dd}");
        Console.WriteLine($"  Total:            {reservation.TotalCost:C}");
        Console.WriteLine("  Use this email address and reservation code in the overview menu");
        Console.WriteLine("  to view your reservation details.");
        ConsoleHelper.WaitForEnter();
    }

    private static void ShowDateErrors(List<ReservationDateErrors> errors)
    {
        foreach (var error in errors)
        {
            string message = error switch
            {
                ReservationDateErrors.CheckInDateInPast => "Check-in must be today or later.",
                ReservationDateErrors.CheckOutDateNotAfterCheckIn =>
                    "Check-out must be after check-in.",
                _ => "Please check your stay dates.",
            };
            Console.WriteLine($"  {message}");
        }
    }

    private static void ShowGuestCountErrors(List<GuestCountErrors> errors)
    {
        foreach (var error in errors)
        {
            string message = error switch
            {
                GuestCountErrors.NoAdults => "Enter at least one adult.",
                GuestCountErrors.NegativeChildren => "The number of children cannot be negative.",
                _ => "Please check the number of guests.",
            };
            Console.WriteLine($"  {message}");
        }
    }

    public static List<string> ValidateRoomQuantity(int quantity, int availableQuantity)
    {
        var service = new ReservationLogic();
        var errors = service.ValidateRoomQuantity(quantity, availableQuantity);
        var messages = new List<string>();

        foreach (var error in errors)
        {
            messages.Add(GetRoomQuantityMessage(error));
        }

        return messages;
    }

    public static bool CanContinueWithRooms(
        int adults,
        int children,
        List<ReservationRoomModel> selectedRooms,
        List<RoomModel> availableRooms,
        List<RoomTypeModel> roomTypes
    )
    {
        var service = new ReservationLogic();
        return service
                .ValidateRoomSelection(adults, children, selectedRooms, availableRooms, roomTypes)
                .Count == 0;
    }

    public static List<string> ValidateRoomSelection(
        int adults,
        int children,
        List<ReservationRoomModel> selectedRooms,
        List<RoomModel> availableRooms,
        List<RoomTypeModel> roomTypes
    )
    {
        var service = new ReservationLogic();
        var errors = service.ValidateRoomSelection(
            adults,
            children,
            selectedRooms,
            availableRooms,
            roomTypes
        );
        var messages = new List<string>();

        foreach (var error in errors)
        {
            messages.Add(GetRoomSelectionMessage(error));
        }

        return messages;
    }

    public static string GetRoomSelectionMessage(RoomSelectionErrors error) =>
        error switch
        {
            RoomSelectionErrors.NoRoomsSelected => "Select at least one room.",
            RoomSelectionErrors.MoreRoomsThanAdults =>
                "Each room needs an adult. Select no more rooms than adults.",
            RoomSelectionErrors.InsufficientCapacity =>
                "Select rooms with enough combined capacity for all adults and children.",
            RoomSelectionErrors.DuplicateRoom =>
                "A room was selected twice. Please change the selection.",
            RoomSelectionErrors.RoomUnavailable =>
                "A selected room is unavailable. Please start again.",
            RoomSelectionErrors.RoomTypeNotFound =>
                "A selected room type could not be found. Please contact reception.",
            _ => "The room selection could not be validated.",
        };

    public static string GetRoomQuantityMessage(RoomQuantityErrors error) =>
        error switch
        {
            RoomQuantityErrors.QuantityBelowOne => "Select at least one room.",
            RoomQuantityErrors.QuantityExceedsAvailability =>
                "There are not enough available rooms of this type.",
            _ => "The room quantity could not be validated.",
        };
}
