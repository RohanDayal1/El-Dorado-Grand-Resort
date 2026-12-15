public static class AdminMenu
{
    private const string Border = "============================================================";

    public static void StartAdminMenu(AccountModel? account)
    {
        if (!new AdminLogic().IsAdmin(account))
        {
            ConsoleHelper.ShowHeader("ACCESS DENIED");
            Console.WriteLine("  Resort administration is only available to administrators.");
            ConsoleHelper.WaitForEnter();
            return;
        }

        bool viewadminmenu = true;
        while (viewadminmenu)
        {
            List<string> options = new()
            {
                "View all registered guests",
                "Manage user accounts",
                "View all reservations",
                "View existing reservation",
                "Edit an existing reservation",
                "Cancel an existing reservation",
                "Open Room Menu",
                "View reviews",
                "View resort statistics",
                "View roomservice requests",
                "Manage resort locations"
            };

            int choice = ConsoleHelper.SelectionMenu(options, "ADMIN MENU");

            if (choice == -1 || choice == -2)
                return;

            switch (choice)
            {
                case 0:
                    ShowAllGuests();
                    break;
                case 1:
                    ManageAccounts();
                    break;
                case 2:
                    ShowAllReservation();
                    break;
                case 3:
                    ShowReservationDetails();
                    break;
                case 4:
                    ShowEditReservation();
                    break;
                case 5:
                    ShowCancelReservation();
                    break;
                case 6:
                    StartRoomMenu();
                    continue;
                case 7:
                    ReviewMenu.ShowAllReviews();
                    continue;
                case 8:
                    StatisticsMenu.Start(account);
                    break;
                case 9:
                    AdminRoomserviceManagement.Start();
                    continue;
                case 10:
                    ManageResortLocations();
                    break;

            }

            if (viewadminmenu)
            {
                Console.Write("Press Enter to return to the admin menu...");
                Console.ReadLine();
            }
        }
    }

    public static void ManageResortLocations()
    {
        ResortLocationsLogic logic = new ResortLocationsLogic();
        while (true)
        {
            List<string> options = new() { "View all locations", "Add a location", "Edit or activate/deactivate a location", "Back" };
            int choice = ConsoleHelper.SelectionMenu(options, "MANAGE RESORT LOCATIONS");
            if (choice < 0 || choice == 3)
                return;
            if (choice == 0)
            {
                foreach (ResortLocationModel location in logic.GetAll())
                    Console.WriteLine($"[{location.ResortLocationId}] {location.Name} | {location.Address} | {(location.IsActive ? "Active" : "Inactive")}");
                ConsoleHelper.WaitForEnter();
            }
            else if (choice == 1)
            {
                string? name = ReadInput("Location name: ");
                if (name == null) return;
                string? description = ReadInput("Description: ");
                if (description == null) return;
                string? address = ReadInput("Address: ");
                if (address == null) return;
                try
                {
                    logic.Add(new ResortLocationModel { Name = name.Trim(), Description = description.Trim(), Address = address.Trim() });
                    Console.WriteLine("Resort location added.");
                }
                catch (Exception ex) { Console.WriteLine($"Location could not be added: {ex.Message}"); }
                ConsoleHelper.WaitForEnter();
            }
            else if (choice == 2)
            {
                List<ResortLocationModel> locations = logic.GetAll();
                foreach (ResortLocationModel location in locations)
                    Console.WriteLine($"[{location.ResortLocationId}] {location.Name} | {(location.IsActive ? "Active" : "Inactive")}");
                int id = ReadInputInt("Location ID: ");
                ResortLocationModel? locationToEdit = locations.FirstOrDefault(item => item.ResortLocationId == id);
                if (locationToEdit == null) { Console.WriteLine("Location not found."); ConsoleHelper.WaitForEnter(); continue; }
                string? name = ReadInput("New name: ");
                if (name == null) return;
                string? description = ReadInput("New description: ");
                if (description == null) return;
                string? address = ReadInput("New address: ");
                if (address == null) return;
                string? active = ReadInput("Active? (y/n): ");
                if (active == null) return;
                locationToEdit.Name = name.Trim();
                locationToEdit.Description = description.Trim();
                locationToEdit.Address = address.Trim();
                locationToEdit.IsActive = active.Equals("y", StringComparison.OrdinalIgnoreCase);
                try { logic.Update(locationToEdit); Console.WriteLine("Resort location updated."); }
                catch (Exception ex) { Console.WriteLine($"Location could not be updated: {ex.Message}"); }
                ConsoleHelper.WaitForEnter();
            }
        }
    }

    public static void StartRoomMenu()
    {
        bool viewroommenu = true;
        while (viewroommenu)
        {
            List<string> options = new()
            {
                "View all rooms",
                "Add or activate a room",
                "Add new room type",
                "Edit a room's type",
                "Edit a roomtype information's",
                "Deactivate a room",
                "View floor plan"
            };

            int choice = ConsoleHelper.SelectionMenu(options, "ROOM MENU");

            if (choice == -1 || choice == -2)
                return;

            switch (choice)
            {
                case 0:
                    ShowAllRooms();
                    break;
                case 1:
                    NewHotelRoom();
                    break;
                case 2:
                    NewRoomType();
                    break;
                case 3:
                    ShowEditRoomTypeOfRoom();
                    break;
                case 4:
                    ShowEditRoomTypeInformation();
                    break;
                case 5:
                    ShowRoomDeactivation();
                    break;
                case 6:
                    ShowFloorPlan();
                    break;
                default:
                    Console.WriteLine("invalid option");
                    continue;
            }

            if (viewroommenu)
            {
                Console.Write("Press Enter to return to the room menu...");
                Console.ReadLine();
            }
        }
    }

    public static void ShowAllGuests()
    {
        ConsoleHelper.ClearScreen();
        var allGuests = new AdminLogic().GetAllGuests();
        foreach (var guest in allGuests)
        {
            Console.WriteLine($"  User ID:         {guest.UserId}");
            Console.WriteLine($"  Name:            {guest.FirstName} {guest.LastName}");
            Console.WriteLine($"  Email:           {guest.Email}");
            Console.WriteLine($"  Phone:           {guest.Phone}");
            Console.WriteLine($"  Date of birth:   {guest.DateOfBirth:yyyy-MM-dd}");
            Console.WriteLine();
        }
    }

    public static void ManageAccounts()
    {
        List<AccountModel> accounts = AccountsLogic.GetAllAccounts();

        if (accounts.Count == 0)
        {
            Console.WriteLine("No accounts found.");
            return;
        }

        List<string> options = [];
        List<string> details = [];

        foreach (AccountModel account in accounts)
        {
            options.Add($"{account.FirstName} {account.LastName} ({account.Email})");
            details.Add($"Account ID: {account.Id} | Current role: {account.Role}\n");
        }

        int choice = ConsoleHelper.SelectionMenu(options, "MANAGE USER ACCOUNTS", null, details);

        if (choice == -1)
            return;

        AccountModel selectedAccount = accounts[choice];

        string information = $"Account ID:       {selectedAccount.Id}\nUser ID:          {selectedAccount.UserId}\nName:             {selectedAccount.FirstName} {selectedAccount.LastName}\nEmail:            {selectedAccount.Email}\nCurrent role:     {selectedAccount.Role}\n";

        List<string> actions = new()
        {
            "Change role"
        };

        int action = ConsoleHelper.SelectionMenu(actions, "ACCOUNT DETAILS", null, null,information);

        if (action == -1)
            return;

        if (action == 0)
        {
            ChangeAccountRole(selectedAccount);
        }
    }

    private static void ChangeAccountRole(AccountModel account)
    {
        List<string> roles =
        [
            "Guest",
            "Receptionist",
            "Service Staff",
            "Resort Manager"
        ];

        int choice = ConsoleHelper.SelectionMenu(roles, "CHANGE ACCOUNT ROLE", information: $"Selected account: {account.FirstName} {account.LastName}\nCurrent role: {account.Role}");

        if (choice == -1)
            return;

        string[] roleValues =
        [
            "guest",
            "receptionist",
            "service_staff",
            "resort_manager"
        ];

        bool changed = AccountsLogic.ChangeRole(account.Id, roleValues[choice]);

        if (changed)
        {
            Console.WriteLine($"\n  Account role successfully changed to {roles[choice]}.");
        }
        else
        {
            Console.WriteLine("\n  Could not change account role.");
        }
    }

    public static void ShowAllReservation()
    {
        ConsoleHelper.ClearScreen();
        List<ResortLocationModel> locations = new ResortLocationsLogic().GetAll();
        List<string> options = new() { "All locations" };
        options.AddRange(locations.Select(location => location.Name));
        int choice = ConsoleHelper.SelectionMenu(options, "RESERVATIONS BY LOCATION", "Choose a resort location");
        if (choice < 0) return;
        int? locationId = choice == 0 ? null : locations[choice - 1].ResortLocationId;
        var allReservation = new AdminLogic().ShowAllReservation(locationId);
        foreach (var reservation in allReservation)
        {
            Console.WriteLine($"  Reservation ID:    {reservation.ReservationId}");
            Console.WriteLine($"  Resort:            {reservation.ResortLocationName}");
            Console.WriteLine($"  Reservation Code:  {reservation.ReservationCode}");
            Console.WriteLine($"  Guest:             {reservation.FirstName} {reservation.LastName}");
            Console.WriteLine($"  Check-in:          {reservation.CheckInDate:yyyy-MM-dd}");
            Console.WriteLine($"  Check-out:         {reservation.CheckOutDate:yyyy-MM-dd}");
            Console.WriteLine($"  Adults:            {reservation.Adults}");
            Console.WriteLine($"  Children:          {reservation.Children}");
            Console.WriteLine($"  Total:             {reservation.TotalCost:C}");
            Console.WriteLine($"  Status:            {reservation.Status}");
            Console.WriteLine();
        }
    }

    public static void ShowReservationDetails()
    {
        ConsoleHelper.ClearScreen();
        string? rCode = ReadInput("Reservation Code: ");
        if (rCode == null)
        {
            return;
        }

        ReservationModel? reservation = new AdminLogic().GetReservation(rCode);
        if (reservation == null)
        {
            Console.WriteLine("Reservation doesn't exist");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"  Reservation ID:    {reservation.ReservationId}");
        Console.WriteLine($"  Resort:            {reservation.ResortLocationName}");
        Console.WriteLine($"  Reservation Code:  {reservation.ReservationCode}");
        Console.WriteLine($"  Guest:             {reservation.FirstName} {reservation.LastName}");
        Console.WriteLine($"  Check-in:          {reservation.CheckInDate:yyyy-MM-dd}");
        Console.WriteLine($"  Check-out:         {reservation.CheckOutDate:yyyy-MM-dd}");
        Console.WriteLine($"  Adults:            {reservation.Adults}");
        Console.WriteLine($"  Children:          {reservation.Children}");
        Console.WriteLine($"  Total:             {reservation.TotalCost:C}");
        Console.WriteLine($"  Status:            {reservation.Status}");
    }

    public static void ShowEditReservation()
    {
        ConsoleHelper.ClearScreen();
        string? rCode = ReadInput("Reservation Code: ");
        if (rCode == null)
        {
            return;
        }

        Console.Write("New Check-in-Date: ");
        string? checkInDate = Console.ReadLine();
        if (!DateTime.TryParse(checkInDate, out DateTime newCheckInDate))
        {
            Console.WriteLine("not a valid date");
            return;
        }

        Console.Write("New Check-Out-Date: ");
        string? checkOutDate = Console.ReadLine();
        if (!DateTime.TryParse(checkOutDate, out DateTime newCheckOutDate))
        {
            Console.WriteLine("not a valid date");
            return;
        }

        List<AdminReservationErrors> errors = new AdminLogic().EditReservation(rCode, newCheckInDate, newCheckOutDate);
        if (errors.Count == 0)
        {
            Console.WriteLine("Reservation updated");
            return;
        }

        foreach (var error in errors)
        {
            string message = error switch
            {
                AdminReservationErrors.ReservationNotFound => "Reservation doesn't exist",
                AdminReservationErrors.InvalidDates => "Invalid dates",
                AdminReservationErrors.ReservationCancelled => "Reservation is cancelled, cannot edit reservation",
                AdminReservationErrors.NoRoomAvailable => "No room of this type is available on these dates",
                _ => "Please check your input and try again."
            };
            Console.WriteLine(message);
        }
    }

    public static void ShowCancelReservation()
    {
        ConsoleHelper.ClearScreen();
        string? rCode = ReadInput("Reservation Code: ");
        if (rCode == null)
        {
            return;
        }

        List<AdminReservationErrors> errors = new AdminLogic().CancelReservation(rCode);

        if (errors.Count == 0)
        {
            Console.WriteLine("Reservation cancelled");
            return;
        }

        foreach (var error in errors)
        {
            string message = error switch
            {
                AdminReservationErrors.ReservationNotFound => "Reservation doesn't exist",
                AdminReservationErrors.ReservationCancelled => "Reservation already cancelled",
                _ => "Please check your input and try again."
            };
            Console.WriteLine(message);
        }
    }

    public static void ShowAllRooms()
    {
        List<RoomDetailModel> Rooms = new AdminLogic().GetAllRooms();
        foreach (var room in Rooms)
        {
            Console.WriteLine();
            Console.WriteLine($"  Resort:          {room.ResortLocationName}");
            Console.WriteLine($"  Room ID:         {room.RoomId}");
            Console.WriteLine($"  RoomTypeID:      {room.Room_Type_Id}");
            Console.WriteLine($"  Room Number:     {room.RoomNumber}");
            Console.WriteLine($"  Room Name:       {room.Name}");
            Console.WriteLine($"  Capacity:        {room.Capacity}");
            Console.WriteLine($"  Price Per Night: {room.PricePerNight}");
            Console.WriteLine($"  BedType:         {room.BedType}");
            Console.WriteLine($"  Status:          {room.Status}");

            Console.WriteLine();
        }
    }

    public static void NewHotelRoom()
    {
        while (true)
        {
            ConsoleHelper.ClearScreen();
            int roomNumber = ReadInputInt("Room number (101-120, 201-220, 301-320, 401-420): ");

            var logic = new AdminLogic();
            RoomModel? searchedRoom = logic.GetRoomByRoomNumber(roomNumber);

            if (searchedRoom != null && searchedRoom.Status == "inactive")
            {   
                Console.WriteLine();
                Console.WriteLine($"Room {roomNumber} already exists and is deactivated");
                while (true)
                {
                    string? choice = ReadInput("Do you want to Activate it? (y/n): ");
                    if (choice == null)
                    {
                        return;
                    }
                    else if (choice == "y" || choice == "Y")
                    {
                        logic.ActivateRoom(roomNumber);
                        Console.WriteLine("Room activated");
                        return;
                    }
                    else if (choice == "n" || choice == "N")
                    {
                        Console.WriteLine("No room got activated/added");
                        return;
                    }
                    else
                    {
                        Console.WriteLine("invalid option");
                    }
                }
            }

            List<ResortLocationModel> locations = new ResortLocationsLogic().GetAll(true);
            if (locations.Count == 0)
            {
                Console.WriteLine("Add an active resort location first.");
                ConsoleHelper.Pause();
                return;
            }
            Console.WriteLine("Choose a resort location");
            foreach (ResortLocationModel location in locations)
                Console.WriteLine($"[{location.ResortLocationId}] {location.Name}");
            int locationId = ReadInputInt("Location ID: ");
            if (!locations.Any(location => location.ResortLocationId == locationId))
            {
                Console.WriteLine("Choose a valid resort location.");
                ConsoleHelper.Pause();
                continue;
            }

            List<RoomTypeModel> allRoomTypes = logic.GetAllRoomTypes();
            if (allRoomTypes.Count == 0)
            {
                Console.WriteLine("No room types exist yet. Add a room type first.");
                ConsoleHelper.Pause();
                return;
            }

            Console.WriteLine("Choose a room type");
            foreach (var roomtype in allRoomTypes)
            {
                Console.WriteLine($"[{roomtype.Room_Type_Id}] {roomtype.Name}");
            }
            int roomTypeId = ReadInputInt("Option: ");

            List<int> allExistingRoomNumbers = logic.GetAllRoomNumbers();

            var errors = logic.ValidateRoom(roomNumber, allRoomTypes, roomTypeId, allExistingRoomNumbers);
            if (errors.Count > 0)
            {
                foreach (var error in errors)
                {
                    string errorMessage = error switch
                                                {
                                                    RoomErrors.InvalidFloor => "The floor must be 1 to 4. For example: 105 is on floor 1.",
                                                    RoomErrors.InvalidRoomNumber => "The room on that floor must be 01 to 20.",
                                                    RoomErrors.InvalidRoomType => "Choose a valid room type.",
                                                    RoomErrors.RoomNumberTaken => $"Room {roomNumber} is already in use.",
                                                    _ => "Please check your input and try again."
                                                };
                    Console.WriteLine(errorMessage);
                }
                ConsoleHelper.Pause();
                continue;
            }

            RoomModel room = new RoomModel{RoomNumber = roomNumber, Room_Type_Id = roomTypeId, ResortLocationId = locationId};
            string? roomTypeName = allRoomTypes.FirstOrDefault(roomtype => roomtype.Room_Type_Id == room.Room_Type_Id)?.Name;

            List<string> lines = new()
            {
                $" RoomNumber:     {room.RoomNumber}",
                $" RoomType:       {room.Room_Type_Id}",
                $" RoomType Name:  {roomTypeName}"
            };

            if (!ShowConfirmation(lines))
            {
                Console.WriteLine("No new room added");
                break;
            }
            logic.AddRoom(room);
            Console.WriteLine("Room added");
            break;
        }
    }

    public static void NewRoomType()
    {
        while (true)
        {
            ConsoleHelper.ClearScreen();
            string? RoomTypeName = ReadInput("Roomtype Name: ");
            if (RoomTypeName == null)
            {
                return;
            }

            string? RoomTypeDescription = ReadInput("Description: ");
            if (RoomTypeDescription == null)
            {
                return;
            }

            int Capacity = ReadInputInt("Capacity: ");

            decimal PricePerNight;
            while (true)
            {
                Console.Write("Price per night: ");
                string? inputPrice = Console.ReadLine()?.Trim();
                if (!decimal.TryParse(inputPrice, out PricePerNight))
                {
                    Console.WriteLine("Invalid input");
                    continue;
                }
                break;
            }

            string? BedType = ReadInput("Bedtype: ");
            if (BedType == null)
            {
                return;
            }
            
            RoomTypeModel roomtype = new RoomTypeModel 
                                    {
                                        Name = RoomTypeName, 
                                        Description = RoomTypeDescription, 
                                        Capacity = Capacity, 
                                        PricePerNight = PricePerNight, 
                                        BedType = BedType
                                    };
            var logic = new AdminLogic();
            var errors = logic.ValidateRoomType(roomtype);

            if (errors.Count > 0)
            {
                foreach (var error in errors)
                {
                    string errorMessage = error switch
                                                {
                                                    RoomTypeErrors.InvalidName => "Room type name is required. Please enter a name.",
                                                    RoomTypeErrors.InvalidDescription => "Description is required. Please enter a short description.",
                                                    RoomTypeErrors.InvalidCapacity => "Capacity must be at least 1 guest and no more than 10.",
                                                    RoomTypeErrors.InvalidPricePerNight => "Price per night must be more than 0.",
                                                    RoomTypeErrors.InvalidBedType => "Bed type is required. Please enter one, like (double) or (twin).",
                                                    _ => "Please check your input and try again."
                                                };
                    Console.WriteLine(errorMessage);
                }
                ConsoleHelper.Pause();
                continue;
            }

            List<string> lines = new()
            {
                $" Name:             {roomtype.Name}",
                $" Description:      {roomtype.Description}",
                $" Capacity:         {roomtype.Capacity}",
                $" Price Per Night:  {roomtype.PricePerNight}",
                $" Bed Type:         {roomtype.BedType}"
            };

            if (!ShowConfirmation(lines))
            {
                Console.WriteLine("No new roomtype got added");
                break;
            }
            new AdminLogic().AddRoomType(roomtype);
            Console.WriteLine("New roomtype added");
            break;
        }
    }

    public static void ShowEditRoomTypeOfRoom()
    {
        while (true)
        {
            ConsoleHelper.ClearScreen();
            int roomNumber = ReadInputInt("Room number: ");

            var logic = new AdminLogic();
            List<RoomErrors> errors = logic.ValidateRoomDeactivation(roomNumber);
            if (errors.Count > 0)
            {
                foreach (var error in errors)
                {
                    string errorMessage = error switch
                                                {
                                                    RoomErrors.RoomNotFound => "No room with that room number exists",
                                                    RoomErrors.RoomHasReservations => "This room has confirmed reservations, so it can't be edited.",
                                                    _ => "Please check your input and try again."
                                                };
                    Console.WriteLine(errorMessage);
                }
                ConsoleHelper.Pause();
                continue;
            }

            List<RoomTypeModel> allRoomTypes = logic.GetAllRoomTypes();
            if (allRoomTypes.Count == 0)
            {
                Console.WriteLine("No room types exist yet. Add a room type first.");
                ConsoleHelper.Pause();
                return;
            }

            Console.WriteLine("Choose a room type");
            foreach (var roomtype in allRoomTypes)
            {
                Console.WriteLine($"[{roomtype.Room_Type_Id}] {roomtype.Name}");
            }
            int roomTypeId = ReadInputInt("Option: ");

            bool result = logic.ValidateRoomTypeId(allRoomTypes, roomTypeId);
            if (!result)
            {
                Console.WriteLine("Choose a valid room type.");
                continue;
            }

            List<RoomDetailModel> allRooms = logic.GetAllRooms();
            string? oldRoomTypeName = allRooms.FirstOrDefault(room => room.RoomNumber == roomNumber)?.Name;
            string? newRoomTypeName = allRoomTypes.FirstOrDefault(roomtype => roomtype.Room_Type_Id == roomTypeId)?.Name;

            List<string> lines = new() 
            {
                $"Confirm changes to room {roomNumber}:",
                $"{oldRoomTypeName} -> {newRoomTypeName}"
            };

            if (!ShowConfirmation(lines))
            {
                Console.WriteLine("Changes abandoned");
                break;
            }

            logic.EditRoomTypeOfRoom(roomNumber, roomTypeId);
            Console.WriteLine("Changes applied");
            break;
        }
    }

    public static void ShowEditRoomTypeInformation()
    {
        while (true)
        {
            ConsoleHelper.ClearScreen();
            int roomTypeId = ReadInputInt("Roomtype id to edit: ");

            var logic = new AdminLogic();
            List<RoomTypeModel> allRoomTypes = logic.GetAllRoomTypes();

            var roomtypeidErrors = logic.ValidateRoomTypeId(allRoomTypes, roomTypeId);
            if (!roomtypeidErrors)
            {
                Console.WriteLine("Not a valid roomtype id.");
                ConsoleHelper.Pause();
                continue;
            }

            string? newRoomTypeName = ReadInput("New roomtype name: ");
            if (newRoomTypeName == null)
            {
                return;
            }

            string? NewRoomTypeDescription = ReadInput("New description: ");
            if (NewRoomTypeDescription == null)
            {
                return;
            }

            int newCapacity = ReadInputInt("New capacity: ");

            decimal newPricePerNight;
            while (true)
            {
                Console.Write("New price per night: ");
                string? inputPrice = Console.ReadLine()?.Trim();
                if (!decimal.TryParse(inputPrice, out newPricePerNight))
                {
                    Console.WriteLine("Invalid input");
                    continue;
                }
                break;
            }

            string? newBedType = ReadInput("New bedtype: ");
            if (newBedType == null)
            {
                return;
            }

            RoomTypeModel roomtype = new RoomTypeModel 
                                    {   Room_Type_Id = roomTypeId,
                                        Name = newRoomTypeName, 
                                        Description = NewRoomTypeDescription, 
                                        Capacity = newCapacity, 
                                        PricePerNight = newPricePerNight, 
                                        BedType = newBedType
                                    };
            var errors = logic.ValidateRoomType(roomtype);
            if (errors.Count > 0)
            {
                foreach (var error in errors)
                {
                    string errorMessage = error switch
                                                {
                                                    RoomTypeErrors.InvalidName => "Room type name is required. Please enter a name.",
                                                    RoomTypeErrors.InvalidDescription => "Description is required. Please enter a short description.",
                                                    RoomTypeErrors.InvalidCapacity => "Capacity must be at least 1 guest and no more than 10.",
                                                    RoomTypeErrors.InvalidPricePerNight => "Price per night must be more than 0.",
                                                    RoomTypeErrors.InvalidBedType => "Bed type is required. Please enter one, like (double) or (twin).",
                                                    _ => "Please check your input and try again."
                                                };
                    Console.WriteLine(errorMessage);
                }
                ConsoleHelper.Pause();
                continue;
            }

            List<string> lines = new()
            {
                $"Confirm changes to roomtype id {roomTypeId}:",
                $" New Name:             {roomtype.Name}",
                $" New Description:      {roomtype.Description}",
                $" New Capacity:         {roomtype.Capacity}",
                $" New Price Per Night:  {roomtype.PricePerNight}",
                $" New Bed Type:         {roomtype.BedType}"
            };

            if (!ShowConfirmation(lines))
            {
                Console.WriteLine("Changes abandoned.");
                break;
            }
            logic.EditRoomTypeInformation(roomtype);
            Console.WriteLine("Changes applied");
            break;
        }
    }

    public static void ShowRoomDeactivation()
    {
        while (true)
        {
            ConsoleHelper.ClearScreen();
            int roomNumber = ReadInputInt("Room number: ");

            var logic = new AdminLogic();

            List<RoomErrors> errors = logic.ValidateRoomDeactivation(roomNumber);
            if (errors.Contains(RoomErrors.RoomAlreadyDeactivated))
            {
                Console.WriteLine("Room is already deactivated");
                return;
            }
            if (errors.Count > 0)
            {
                foreach (var error in errors)
                {
                    string errorMessage = error switch
                                                {
                                                    RoomErrors.RoomNotFound => "No room with that room number exists",
                                                    RoomErrors.RoomHasReservations => "This room has confirmed reservations, so it can't be deactivated.",
                                                    _ => "Please check your input and try again."
                                                };
                    Console.WriteLine(errorMessage);
                }
                ConsoleHelper.Pause();
                continue;
            }
            
            List<RoomDetailModel> rooms = logic.GetAllRooms();
            RoomDetailModel room = rooms.First(roomdetail => roomdetail.RoomNumber == roomNumber);
            List<string> lines = new()
            {
                "Room to deactivate:",
                $"Room Id:        {room.RoomId}",
                $"Room Number:    {room.RoomNumber}",
                $"Roomtype Id:    {room.Room_Type_Id}",
                $"Roomtype Name:  {room.Name}"
            };

            if (!ShowConfirmation(lines))
            {
                Console.WriteLine("No room got deactivated");
                break;
            }
            logic.DeactivateRoom(roomNumber);
            Console.WriteLine("Room deactivated");
            break;
        }
    }

    public static string? ReadInput(string message)
    {
        while (true)
        {
            Console.Write($"{message}");
            string? input = Console.ReadLine()?.Trim();
            if (input == null || input == "q" || input == "Q") {return null;}
            return input;
        }
    }

    public static int ReadInputInt(string message)
    {
        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine()?.Trim();
            if (!int.TryParse(input, out int intOutput))
            {
                Console.WriteLine("Invalid input");
                continue;
            }
            return intOutput;
        }
    }

    public static bool ShowConfirmation(List<string> lines)
    {
        Console.WriteLine();
        Console.WriteLine("CONFIRM DETAILS");
        foreach (var line in lines)
        {
            Console.WriteLine(line);
        }
        Console.WriteLine();

        while (true)
        {
            Console.Write("Confirm these details? (y/n): ");
            string? choice = Console.ReadLine()?.Trim().ToLower();
            if (choice == "y")
                return true;
            if (choice == "n")
                return false;
            Console.WriteLine("Invalid input");
        }
    }

    public static void ShowFloorPlan()
    {
        Console.WriteLine();
        List<RoomDetailModel> rooms = new AdminLogic().GetFloorPlan();

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Green: Available");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Yellow: Reserved");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Red: Occupied today");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("Gray: Maintenance");
        Console.ResetColor();

        for (int floor = 4; floor >= 1; floor--)
        {
            List<RoomDetailModel> floorRooms = [];
            foreach (var room in rooms)
            {
                if (room.RoomNumber / 100 == floor)
                {
                    floorRooms.Add(room);
                }
            }

            Console.Write("-----");
            foreach (var room in floorRooms)
            {
                Console.Write("-------");
            }
            Console.WriteLine("-");

            Console.Write($"| F{floor} ");
            foreach (var room in floorRooms)
            {
                Console.Write("|  ");
                Console.ForegroundColor = room.RoomAvailability switch
                {
                    RoomAvailability.Maintenance => ConsoleColor.DarkGray,
                    RoomAvailability.Occupied => ConsoleColor.Red,
                    RoomAvailability.Reserved => ConsoleColor.Yellow,
                    RoomAvailability.Available => ConsoleColor.Green,
                    _ => ConsoleColor.White
                };
                Console.Write($"{room.RoomNumber} ");
                Console.ResetColor();
            }
            Console.WriteLine("|");

            Console.Write("-----");
            foreach (var room in floorRooms)
            {
                Console.Write("-------");
            }
            Console.WriteLine("-");
        }

        while (true)
        {
            string? choice = ReadInput("Choose a room number for additional information, q to go back: ");
            if (choice == null) {return;}

            if (!int.TryParse(choice, out int number))
            {
                Console.WriteLine("invalid input");
                continue;
            }

            RoomDetailModel? chosenRoom = null;
            foreach (var room in rooms)
            {
                if (room.RoomNumber == number)
                {
                    chosenRoom = room;
                    break;
                }
            }
            if (chosenRoom == null)
            {
                Console.WriteLine("Room not found, try again.");
                continue;
            }
            
            Console.WriteLine();
            Console.WriteLine($"Room number:  {chosenRoom.RoomNumber}");
            Console.WriteLine($"Room type:    {chosenRoom.Name}");
            Console.WriteLine($"Capacity:     {chosenRoom.Capacity}");
            Console.WriteLine($"Availability: {chosenRoom.RoomAvailability}");
            Console.WriteLine();
        }
    }

    public static void ShowFloorPlanNonAdmin()
    {
        Console.WriteLine();
        List<RoomDetailModel> rooms = new AdminLogic().GetFloorPlan();

        for (int floor = 4; floor >= 1; floor--)
        {
            List<RoomDetailModel> floorRooms = [];
            foreach (var room in rooms)
            {
                if (room.RoomNumber / 100 == floor)
                {
                    floorRooms.Add(room);
                }
            }

            Console.Write("-----");
            foreach (var room in floorRooms)
            {
                Console.Write("-------");
            }
            Console.WriteLine("-");

            Console.Write($"| F{floor} ");
            foreach (var room in floorRooms)
            {
                Console.Write("|  ");
                Console.Write($"{room.RoomNumber} ");
            }
            Console.WriteLine("|");

            Console.Write("-----");
            foreach (var room in floorRooms)
            {
                Console.Write("-------");
            }
            Console.WriteLine("-");
        }
        ConsoleHelper.WaitForEnter();
    }
}
