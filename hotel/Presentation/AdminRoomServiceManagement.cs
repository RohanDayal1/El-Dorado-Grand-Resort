using System.Security.Cryptography.X509Certificates;

public static class AdminRoomserviceManagement
{
    public static void Start()
    {
        List<string> options =
        [
            "All",
            "Incoming",
            "Confirmed",
            "In Progress",
            "Dispatched",
            "Completed"
        ];

        int choice = ConsoleHelper.SelectionMenu(options,"Roomservice Management", null,null,null,false);

        if (choice == -1 || choice == -2)
            return;

        switch (choice)
        {
            case 0:
                ShowAllRequests();
                break;
            case 1:
            case 2:
            case 3:
            case 4:
                ShowRequestsBy("");
                break;
                
        }
    }

    public static void ShowAllRequests()
    {
        
    }

    public static void ShowRequestsBy(string filter)
    {
        
    }
}