
public static class AccountSettingsMenu
{
    private const string Border = "============================================================";

    public static void Start(AccountModel account)
    {
        AccountSettingsLogic logic = new AccountSettingsLogic();

        while (true)
        {
            UserModel? user = logic.GetUserDetails(account);
            if (user == null)
            {
                ConsoleHelper.ShowHeader("ACCOUNT SETTINGS");
                Console.WriteLine("  Your account details could not be loaded.");
                ConsoleHelper.WaitForEnter();
                return;
            }

            List<string> options = new List<string>
            {
                "Change first name",
                "Change last name",
                "Change phone number",
                "Change date of birth",
                "Change password",
                "Back"
            };

            int choice = ConsoleHelper.SelectionMenu(options, "ACCOUNT SETTINGS", information: BuildDetails(user));

            switch (choice)
            {
                case 0:
                    ChangeDetail(logic, account, user, AccountSettingsField.FirstName);
                    break;
                case 1:
                    ChangeDetail(logic, account, user, AccountSettingsField.LastName);
                    break;
                case 2:
                    ChangeDetail(logic, account, user, AccountSettingsField.Phone);
                    break;
                case 3:
                    ChangeDetail(logic, account, user, AccountSettingsField.DateOfBirth);
                    break;
                case 4:
                    ChangePassword(logic, account);
                    break;
                default:
                    return;
            }
        }
    }

    private static string BuildDetails(UserModel user)
    {
        return $"  First name:     {user.FirstName}\n" +
               $"  Last name:      {user.LastName}\n" +
               $"  Email:          {user.Email}\n" +
               $"  Phone:          {user.Phone}\n" +
               $"  Date of birth:  {FormatDate(user.DateOfBirth)}\n";
    }

    private static void ChangeDetail(AccountSettingsLogic logic, AccountModel account, UserModel user, AccountSettingsField field)
    {
        string label = GetLabel(field);
        string oldValue = GetCurrentValue(user, field);
        string newValue;


        while (true)
        {
            ConsoleHelper.ShowHeader($"CHANGE {label.ToUpper()}");
            Console.WriteLine($"  Current {label.ToLower()}: {oldValue}");
            if (field == AccountSettingsField.DateOfBirth)
            {
                Console.WriteLine("  Use the format yyyy-MM-dd.");
            }
            Console.WriteLine();
            Console.Write($"  New {label.ToLower()}: ");
            newValue = (Console.ReadLine() ?? string.Empty).Trim();

            string? error = logic.ValidateField(field, newValue, DateTime.Today);
            if (error == null)
            {
                break;
            }

            Console.WriteLine();
            Console.WriteLine($"  {error}");
            if (!TryAgain())
            {
                return;
            }
        }

        if (!Confirm(label, oldValue, newValue))
        {
            Console.WriteLine("\n  Change cancelled. Nothing was saved.");
            ConsoleHelper.Pause("  Press any key to go back...");
            return;
        }

        if (logic.UpdateField(account, field, newValue))
        {
            Console.WriteLine($"\n  Your {label.ToLower()} has been changed.");
        }
        else
        {
            Console.WriteLine($"\n  Something went wrong. Your {label.ToLower()} was not changed.");
        }

        ConsoleHelper.Pause("  Press any key to go back...");
    }

    private static void ChangePassword(AccountSettingsLogic logic, AccountModel account)
    {
        ConsoleHelper.ShowHeader("CHANGE PASSWORD");
        Console.Write("  Current password: ");
        string currentPassword = ReadHiddenInput();

        if (!logic.CheckCurrentPassword(account, currentPassword))
        {
            Console.WriteLine("\n  The current password is wrong. Your password was not changed.");
            ConsoleHelper.Pause("  Press any key to go back...");
            return;
        }

        while (true)
        {
            ConsoleHelper.ShowHeader("CHANGE PASSWORD");
            Console.WriteLine("  Password requirements:");
            Console.WriteLine("  - 8 to 20 characters long");
            Console.WriteLine("  - At least 1 uppercase character");
            Console.WriteLine("  - At least 1 digit");
            Console.WriteLine("  - At least 1 special character");
            Console.WriteLine();

            Console.Write("  New password: ");
            string newPassword = ReadHiddenInput();
            Console.Write("  Repeat new password: ");
            string repeatedPassword = ReadHiddenInput();

            List<string> errors = logic.ValidateNewPassword(newPassword, repeatedPassword);
            if (errors.Count == 0)
            {
                if (!Confirm("password", "********", "********"))
                {
                    Console.WriteLine("\n  Change cancelled. Nothing was saved.");
                }
                else if (logic.ChangePassword(account, currentPassword, newPassword, repeatedPassword))
                {
                    Console.WriteLine("\n  Your password has been changed.");
                }
                else
                {
                    Console.WriteLine("\n  Something went wrong. Your password was not changed.");
                }

                ConsoleHelper.Pause("  Press any key to go back...");
                return;
            }

            Console.WriteLine();
            foreach (string error in errors)
            {
                Console.WriteLine($"  {error}");
            }

            if (!TryAgain())
            {
                return;
            }
        }
    }

    private static bool Confirm(string label, string oldValue, string newValue)
    {
        Console.WriteLine();
        Console.WriteLine(Border);
        Console.WriteLine($"  Old {label.ToLower()}: {oldValue}");
        Console.WriteLine($"  New {label.ToLower()}: {newValue}");
        Console.WriteLine(Border);

        while (true)
        {
            Console.Write("  Save this change? (y/n): ");
            string answer = (Console.ReadLine() ?? string.Empty).Trim().ToLower();

            if (answer == "y")
                return true;
            if (answer == "n")
                return false;

            Console.WriteLine("  Please type y or n.");
        }
    }

    private static bool TryAgain()
    {
        Console.WriteLine();
        Console.WriteLine("  Press any key to try again or ESC to go back...");
        return Console.ReadKey(true).Key != ConsoleKey.Escape;
    }


    private static string ReadHiddenInput()
    {
        string input = string.Empty;

        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return input;
            }

            if (key.Key == ConsoleKey.Backspace)
            {
                if (input.Length > 0)
                {
                    input = input.Substring(0, input.Length - 1);
                    Console.Write("\b \b");
                }
            }
            else if (!char.IsControl(key.KeyChar))
            {
                input += key.KeyChar;
                Console.Write("*");
            }
        }
    }

    private static string GetLabel(AccountSettingsField field)
    {
        switch (field)
        {
            case AccountSettingsField.FirstName:
                return "First name";
            case AccountSettingsField.LastName:
                return "Last name";
            case AccountSettingsField.Phone:
                return "Phone number";
            default:
                return "Date of birth";
        }
    }

    private static string GetCurrentValue(UserModel user, AccountSettingsField field)
    {
        switch (field)
        {
            case AccountSettingsField.FirstName:
                return user.FirstName;
            case AccountSettingsField.LastName:
                return user.LastName;
            case AccountSettingsField.Phone:
                return user.Phone;
            default:
                return FormatDate(user.DateOfBirth);
        }
    }

    private static string FormatDate(DateTime? date)
    {
        return date.HasValue ? date.Value.ToString("yyyy-MM-dd") : "-";
    }
}
