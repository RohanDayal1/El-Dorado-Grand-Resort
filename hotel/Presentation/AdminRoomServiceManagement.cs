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
    }
}