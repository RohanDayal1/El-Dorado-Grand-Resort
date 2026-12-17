
public static class ServiceStaffMenu
{
    private static readonly RoomServiceLogic _logic = new RoomServiceLogic();

    public static void Start(AccountModel? account)
    {
        if (account == null || account.Role != "service_staff")
        {
            ConsoleHelper.ShowHeader("ACCESS DENIED");
            Console.WriteLine("  This menu is only available to Service Staff.");
            ConsoleHelper.WaitForEnter();
            return;
        }

        while (true)
        {
            List<string> options = new()
            {
                "View pending requests",
                "View all requests",
                "Update request status"
            };

            int choice = ConsoleHelper.SelectionMenu(options, "SERVICE STAFF MENU");

            if (choice == -1 || choice == -2)
                return;

            switch (choice)
            {
                case 0:
                    ShowOrders(true);
                    break;
                case 1:
                    ShowOrders(false);
                    break;
                case 2:
                    UpdateRequestStatus();
                    break;
            }
        }
    }

    private static void ShowOrders(bool pendingOnly)
    {
        ConsoleHelper.ClearScreen();

        List<RoomServiceOrderModel> orders = _logic.GetAllOrders();

        if (pendingOnly)
        {
            orders = _logic.GetAllOrders(true);
        }

        if (orders.Count == 0)
        {
            Console.WriteLine(pendingOnly ? "There are no pending requests." : "There are no room service requests.");

            ConsoleHelper.WaitForEnter();
            return;
        }

        List<string> options = new();
        List<string> details = new();

        foreach (RoomServiceOrderModel order in orders)
        {
            options.Add($"Request #{order.Id} | {order.ResortLocationName} | Room {order.RoomNumber} | {order.Status}");

            string items = string.Join(", ", order.Items.Select(item => $"{item.Name} x{item.Quantity}"));

            details.Add($"Date: {order.Date:dd-MM-yyyy HH:mm} | Items: {items} | Total: €{order.Total:F2}");
        }

        int choice = ConsoleHelper.SelectionMenu(options, pendingOnly ? "PENDING REQUESTS" : "ALL REQUESTS", null, details);

        if (choice == -1)
            return;

        ShowOrderDetails(orders[choice]);
    }

    private static void UpdateRequestStatus()
    {
        ConsoleHelper.ClearScreen();

        List<RoomServiceOrderModel> orders = _logic.GetAllOrders();

        if (orders.Count == 0)
        {
            Console.WriteLine("There are no room service requests.");
            ConsoleHelper.WaitForEnter();
            return;
        }

        List<string> options = new();
        List<string> details = new();

        foreach (RoomServiceOrderModel order in orders)
        {
            options.Add($"Request #{order.Id} | {order.ResortLocationName} | Room {order.RoomNumber} | {order.Status}");
            details.Add($"Date: {order.Date:dd-MM-yyyy HH:mm} | Total: €{order.Total:F2}");
        }

        int choice = ConsoleHelper.SelectionMenu(options, "UPDATE REQUEST STATUS", null, details);

        if (choice == -1)
            return;

        RoomServiceOrderModel selectedOrder = orders[choice];

        List<string> statuses = new()
        {
            "Pending",
            "In Progress",
            "Completed",
            "Cancelled"
        };

        int statusChoice = ConsoleHelper.SelectionMenu(
            statuses,
            "CHANGE REQUEST STATUS",
            information: $"Request number: {selectedOrder.Id}\nResort: {selectedOrder.ResortLocationName}\nRoom number: {selectedOrder.RoomNumber}\nCurrent status: {selectedOrder.Status}"
        );

        if (statusChoice == -1)
            return;

        bool updated = _logic.UpdateOrderStatus(selectedOrder.Id, statuses[statusChoice]);

        if (updated)
        {
            Console.WriteLine($"\nRequest #{selectedOrder.Id} status changed to {statuses[statusChoice]}.");
        }
        else
        {
            Console.WriteLine("\nCould not update the request status.");
        }

        ConsoleHelper.WaitForEnter();
    }

    private static void ShowOrderDetails(RoomServiceOrderModel order)
    {
        ConsoleHelper.ClearScreen();

        Console.WriteLine("ROOM SERVICE REQUEST DETAILS");
        Console.WriteLine("============================================================");
        Console.WriteLine($"Request number: {order.Id}");
        Console.WriteLine($"Resort:         {order.ResortLocationName}");
        Console.WriteLine($"Room number:    {order.RoomNumber}");
        Console.WriteLine($"Date:           {order.Date:dd-MM-yyyy HH:mm}");
        Console.WriteLine($"Status:         {order.Status}");
        Console.WriteLine();
        Console.WriteLine("ORDER ITEMS");

        foreach (RoomServiceOrderItemModel item in order.Items)
        {
            Console.WriteLine($"  {item.Name} x{item.Quantity} | €{item.Price * item.Quantity:F2}");
        }

        Console.WriteLine();
        Console.WriteLine($"Total: €{order.Total:F2}");

        ConsoleHelper.WaitForEnter();
    }
}