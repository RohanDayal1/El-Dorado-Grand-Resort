
public static class ReceptionistMenu
{
    public static void Start(AccountModel? account)
    {
        if (account == null || account.Role != "receptionist")
        {
            ConsoleHelper.ShowHeader("ACCESS DENIED");
            Console.WriteLine("  This menu is only available to Receptionists.");
            ConsoleHelper.WaitForEnter();
            return;
        }

        while (true)
        {
            List<string> options = new()
            {
                "View all registered guests",
                "View all reservations",
                "View existing reservation",
                "Edit an existing reservation",
                "Cancel an existing reservation",
                "View all rooms",
                "View floor plan",
                "View reviews"
            };

            int choice = ConsoleHelper.SelectionMenu(options, "RECEPTIONIST MENU");

            if (choice == -1 || choice == -2)
                return;

            switch (choice)
            {
                case 0:
                    AdminMenu.ShowAllGuests();
                    break;
                case 1:
                    AdminMenu.ShowAllReservation();
                    break;
                case 2:
                    AdminMenu.ShowReservationDetails();
                    break;
                case 3:
                    AdminMenu.ShowEditReservation();
                    break;
                case 4:
                    AdminMenu.ShowCancelReservation();
                    break;
                case 5:
                    ConsoleHelper.ClearScreen();
                    AdminMenu.ShowAllRooms();
                    break;
                case 6:
                    ConsoleHelper.ClearScreen();
                    AdminMenu.ShowFloorPlan();
                    break;
                case 7:
                    ReviewMenu.ShowAllReviews();
                    continue;
            }

            Console.Write("\nPress Enter to return to the receptionist menu...");
            Console.ReadLine();
        }
    }
}