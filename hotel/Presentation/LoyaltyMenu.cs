public static class LoyaltyMenu
{
    public static void ShowLoyaltyPoints(AccountModel? account)
    {
        List<ReservationModel> userReservations = new LoyaltyLogic().GetReservationsForUser(account.UserId);
        DateTime today = DateTime.Today;

        int balance = new LoyaltyLogic().GetPointBalance(userReservations, today);
        
        ConsoleHelper.ShowHeader("LOYALTY PROGRAM");
        Console.WriteLine();
        Console.WriteLine($"Point balance: {balance} points");
        Console.WriteLine();
        Console.WriteLine("How it works:");
        Console.WriteLine("earn 1 point per €10 spent.");
        Console.WriteLine("10 points = €1 off your next stay.");
        Console.WriteLine();
        ConsoleHelper.WaitForEnter();

    }
}