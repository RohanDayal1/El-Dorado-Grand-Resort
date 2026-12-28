public static class DiscountCodeMenu
{
    public static void StartDiscountCodeMenu()
    {
        bool viewdiscountmenu = true;
        while (viewdiscountmenu)
        {
            List<string> options = new()
            {
                "View all discount codes",
                "Create/Activate a discount code",
            };

            int choice = ConsoleHelper.SelectionMenu(options, "DISCOUNT CODE MENU");
            if (choice == -1 || choice == -2)
                return;

            switch (choice)
            {
                case 0:
                    ShowAllDiscountCode();
                    break;
                case 1:
                    CreateDiscountCode();
                    break;
            }

        }
    }

    public static void ShowAllDiscountCode()
    {
        while (true)
        {
            ConsoleHelper.ClearScreen();

            List<DiscountCodeModel> allCodes = new DiscountCodeLogic().GetAllDiscountCodes();
            if (allCodes.Count == 0)
            {
                Console.WriteLine("No available discount codes");
                ConsoleHelper.Pause();
                return;
            }
            List<string> options = new();

            int width = allCodes.Max(c => c.DiscountCode.Length);
            foreach (var code in allCodes)
            {
                string percentText = code.Percentage + "%";
                options.Add($"{code.DiscountCode.PadRight(width + 2)} {percentText, -3}  {code.ExpirationDate:yyyy-MM-dd}  {code.Status}");
            }

            int choice = ConsoleHelper.SelectionMenu(options, "DISCOUNT CODES");
            if (choice == -1 || choice == -2)
                    return;
            
            DiscountCodeModel selectedCode = allCodes[choice];
            DiscountCodeOptions(selectedCode);
        }
    }

    public static void DiscountCodeOptions(DiscountCodeModel code)
    {
        while (true)
        {
            ConsoleHelper.ClearScreen();
            List<string> options = new()
            {
                "Edit Discount Code",
                "Deactivate code",
            };

            int choice = ConsoleHelper.SelectionMenu(options, $"DISCOUNT CODE: {code.DiscountCode}");
            if (choice == -1 || choice == -2)
                    return;

            switch (choice)
            {
                case 0:
                    ShowEditDiscountCode(code);
                    break;
                case 1:
                    ShowDiscountCodeDeactivation(code);
                    break;
            }
        }
    
    }


    public static void CreateDiscountCode()
    {
        ConsoleHelper.ClearScreen();
        var logic = new DiscountCodeLogic();
        DateTime newExpirationDate;
        while (true)
        {
            string? newlyCode = AdminMenu.ReadInput("Enter a code (for example WINTER10, q to go back): ")?.ToUpper();
            if (newlyCode == null)
            {
                return;
            }
            newlyCode = newlyCode.Trim();
            var codeExists = logic.GetDiscountCode(newlyCode);
            if (codeExists != null && codeExists.Status == "active")
            {
                Console.WriteLine("Code already exists and is active");
                ConsoleHelper.Pause();
                return;
            }
            if (codeExists != null && codeExists.Status == "inactive")
            {
                Console.WriteLine($"Discount code '{newlyCode}' already exists and is deactivated");
                while (true)
                {
                    string? choice = AdminMenu.ReadInput("Do you want to Activate it? (y/n): ")?.ToUpper();
                    if (choice == null)
                        return;

                    else if (choice == "Y")
                    {
                        logic.ActivateDiscountCode(newlyCode);
                        if (codeExists.ExpirationDate < DateTime.Today)
                        {
                            Console.WriteLine("Code activated, but it has expired. Use Edit to set a new expiration date");
                        }
                        else
                            Console.WriteLine("Code Activated");
                        return;
                    }

                    else if (choice == "N")
                        return;
                    
                    else
                        Console.WriteLine("invalid input");
                }
            }

            int? discountPercentage = AdminMenu.ReadInputInt("Percentage (between 1 and 25): ");
            if (discountPercentage == null)
                return;
            while (true)
            {
                Console.Write("New expiration date: ");
                string? newdate = Console.ReadLine();
                if (!DateTime.TryParse(newdate, out newExpirationDate))
                {
                    Console.WriteLine("not a valid date");
                    continue;
                }
                break;
            }

            DiscountCodeModel discount = new DiscountCodeModel 
                {
                    DiscountCode = newlyCode, 
                    Percentage = discountPercentage.Value,
                    ExpirationDate = newExpirationDate
                };
            
            List<DiscountCodeErrors> errors = new DiscountCodeLogic().ValidateDiscountCode(discount);
            if (errors.Count == 0)
            {
                new DiscountCodeLogic().SaveDiscountCode(discount);
                Console.WriteLine("Discount code added");
                ConsoleHelper.Pause();
                return;
            }

            foreach (var error in errors)
            {
                string message = error switch
                {
                    DiscountCodeErrors.InvalidNewCode => "Invalid code, please enter a valid code between 3 and 20 characters",
                    DiscountCodeErrors.InvalidPercentage => "Invalid percentage, it has to be between 1 and 25",
                    DiscountCodeErrors.InvalidDate => "Invalid date, the expiration date has to be today or later",
                    _ => "Please check your input and try again."
                };
                Console.WriteLine(message);
            }
            ConsoleHelper.Pause();
        }
    }

    public static void ShowEditDiscountCode(DiscountCodeModel code)
    {
        ConsoleHelper.ClearScreen();
        int? newPercentage = AdminMenu.ReadInputInt("New percentage: ");
        if (newPercentage == null)
            return;

        Console.Write("New expiration date: ");
        string? newdate = Console.ReadLine();
        if (!DateTime.TryParse(newdate, out DateTime newExpirationDate))
        {
            Console.WriteLine("not a valid date");
            return;
        }

        DiscountCodeModel editedCode = new DiscountCodeModel 
            {
                DiscountCode = code.DiscountCode,
                Percentage = newPercentage.Value,
                ExpirationDate = newExpirationDate
            };
        
        List<DiscountCodeErrors> errors = new DiscountCodeLogic().ValidateDiscountCode(editedCode);
        if (errors.Count > 0)
        {
            foreach (var error in errors)
            {
                string message = error switch
                {
                    DiscountCodeErrors.InvalidNewCode => "Invalid code, please enter a valid code between 3 and 20 characters",
                    DiscountCodeErrors.InvalidPercentage => "Invalid percentage, it has to be between 1 and 25",
                    DiscountCodeErrors.InvalidDate => "Invalid date, the expiration date has to be today or later",
                    _ => "Please check your input and try again."
                };
                Console.WriteLine(message);
            }
            ConsoleHelper.Pause();
            return;
        }
        
        while (true)
        {
            ShowCodeDetails(editedCode);
            string? saveInput = AdminMenu.ReadInput("Save the changed details? (y/n): ")?.ToUpper();

            if (saveInput == "Y")
            {
                new DiscountCodeLogic().EditDiscountCode(editedCode);
                Console.WriteLine("Changes saved");
                return;
            }
            else if (saveInput == "N")
            {
                Console.WriteLine("No code got added");
                return;
            }
            else
                continue;
        }
    }

    public static void ShowDiscountCodeDeactivation(DiscountCodeModel code)
    {
        new DiscountCodeLogic().DeactivateDiscountCode(code.DiscountCode);
        Console.WriteLine("Code deactivated");
        ConsoleHelper.Pause();
    }

    public static void ShowCodeDetails(DiscountCodeModel code)
    {
        Console.WriteLine();
        Console.WriteLine($"Code:       {code.DiscountCode}");
        Console.WriteLine($"Percentage: {code.Percentage}%");
        Console.WriteLine($"Expiration: {code.ExpirationDate:yyyy-MM-dd}");
    }

}