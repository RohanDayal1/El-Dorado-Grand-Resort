public static class AdminRoomserviceManagement
{
    private static readonly RoomServiceLogic _logic = new RoomServiceLogic();

    public static void Start()
    {
        List<string> options =
        [
            "All",
            "Incoming",
            "Confirmed",
            "In Progress",
            "Dispatched",
            "Completed",
            "Cancelled"
        ];

        while (true)
        {
            
        
            int choice = ConsoleHelper.SelectionMenu(options,"Roomservice Management", "Choose an option", null,"Search Room Service orders by:\n",false);

            if (choice == -1 || choice == -2)
                return;

            switch (choice)
            {
                case 0:
                    ShowRequestsBy("All");
                    continue;
                case 1:
                    ShowRequestsBy("Pending");
                    continue;
                case 2:
                    ShowRequestsBy("Confirmed");
                    continue;
                case 3:
                    ShowRequestsBy("In Progress");
                    continue;
                case 4:
                    ShowRequestsBy("Dispatched");
                    continue;
                case 5:
                    ShowRequestsBy("Completed");
                    continue;
                case 6:
                    ShowRequestsBy("Cancelled");
                    continue;
            }
        }
    }

    public static void ShowRequestsBy(string filter)
    {
        List<RoomServiceOrderModel> orders = _logic.GetAllOrders();

        if (filter != "All")
        {
            orders = orders.Where(order => order.Status == filter).ToList();
        }

        if (orders.Count == 0)
        {
            ConsoleHelper.ShowHeader("ROOM SERVICE ORDERS");
            Console.WriteLine("  No orders found.");
            ConsoleHelper.Pause("Press any key to return");
            return;
        }
        List<string> options = orders.Select(order => $"Order {order.Id} | {order.ResortLocationName} | Room {order.RoomNumber} | {order.Status} | €{order.Total:F2}").ToList();

        int choice = ConsoleHelper.SelectionMenu(options, "ROOM SERVICE ORDERS", $"Orders: {filter}");

        if (choice == -1 || choice == -2)
            return;

        ShowOrderDetails(orders[choice]);
    }

    private static void ShowOrderDetails(RoomServiceOrderModel order)
    {
        while (true)
        {
            List<string> options = new List<string>
            {
                "Update status",
                "Back"
            };

            string information = "  ROOM SERVICE ORDER DETAILS\n\n";
            information += $"  Order: {order.Id} | Resort: {order.ResortLocationName} | Room: {order.RoomNumber} | Date: {order.Date:yyyy-MM-dd HH:mm}\n";
            information += $"  Current status: {order.Status} | Total: €{order.Total:F2}\n\n";

            foreach (RoomServiceOrderItemModel item in order.Items)
            {
                string quantity = item.Quantity > 1 ? $" x {item.Quantity}" : "";
                information += $"  {item.Name}{quantity} | €{item.Price * item.Quantity:F2}\n";
            }

            int choice = ConsoleHelper.SelectionMenu(options, "ORDER DETAILS", "Manage room service order", false, information);

            if (choice == 0)
            {
                UpdateOrderStatus(order);
            }
            else
            {
                break;
            }
        }
    }

    private static void UpdateOrderStatus(RoomServiceOrderModel order)
    {
        List<string> statuses = new List<string>
        {
            "Pending",
            "Confirmed",
            "In Progress",
            "Dispatched",
            "Completed",
            "Cancelled"
        };

        int choice = ConsoleHelper.SelectionMenu(statuses, "UPDATE ORDER STATUS", $"Current status: {order.Status}");

        if (choice == -1 || choice == -2)
            return;

        string status = statuses[choice];

        _logic.UpdateStatus(order.Id, status);
        order.Status = status;

        Console.WriteLine("\n  Order status updated successfully.");
        ConsoleHelper.WaitForEnter();
    }
}