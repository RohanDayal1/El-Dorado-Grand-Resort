public static class Menu
{
	private const string Border = "============================================================";

	public static void Start()
	{
		bool running = true;
		AccountModel? signedInAccount = null;

		while (running)
		{
			ShowHomePage(signedInAccount);

			List<string> options = new List<string>
			{
				"About us",
				"Our facilities",
				"Contact us",
				signedInAccount == null ? "Login" : "My home",
				signedInAccount == null ? "Register" : "Log out",
				signedInAccount == null ? "Make a reservation (guest checkout)" : "View my reservations",
				signedInAccount == null ? "Reservation overview (email + code)" : "Make a reservation",
			};
			
			if (signedInAccount != null)
			{
				options.Add("Room Service");
				options.Add("Activities");
				options.Add("Loyalty program");
				options.Add("Account settings");
			}

			if (new AdminLogic().IsAdmin(signedInAccount))
			{
				options.Add("Admin menu");
			}
			else
			{
				options.Add("Floor plan");
			}

			options.Add("Exit");

			int choice = ConsoleHelper.SelectionMenu(options, "MAIN MENU");

			if (choice == -1 || choice == -2)
			{
				Console.WriteLine("\nThank you for visiting El Dorado Grand Resort. See you soon!");
				return;
			}

			switch (choice)
			{
				case 0:
					ShowAboutUs();
					break;
				case 1:
					FacilitiesMenu.Start(signedInAccount);
					break;
				case 2:
					ShowPage("CONTACT US", new[]
					{
						"Our team will be happy to help you.",
						"",
						"Email:   info@eldoradograndresort.com",
						"Resort:  El Dorado Grand Resort",
						"Address:  123 Paradise Road, Beach City, Country",
						"Phone:   +1 (555) 123-4567"
					});
					break;
				case 3:
					if (signedInAccount == null)
					{
						signedInAccount = Login();
						if (signedInAccount != null)
						{
							ShowMemberHome(signedInAccount);
						}
					}
					else
					{
						ShowMemberHome(signedInAccount);
					}
					break;
				case 4:
					if (signedInAccount == null)
					{
						Register();
					}
					else
					{
						Console.WriteLine($"\n  You have been logged out, {signedInAccount.FirstName} {signedInAccount.LastName}.");
						signedInAccount = null;
						new AccountsLogic().Logout();
					}
					break;
				case 5:
					if (signedInAccount == null)
					{
						ReservationMenu.Start();
					}
					else
					{
						ReservationPresentation.ShowReservations(signedInAccount);
					}
					break;
				case 6:
					if (signedInAccount == null)
					{
						ReservationOverview.LookupReservation();
					}
					else
					{
						ReservationMenu.Start(signedInAccount);
					}
					break;
				case 7:
					if (signedInAccount != null)
					{
						RoomService.Start(signedInAccount);
					}
					else
					{
						AdminMenu.ShowFloorPlanNonAdmin();
					}
					break;
				case 8:
					if (signedInAccount != null)
					{
						ActivitiesMenu.Start(signedInAccount);
					}
					else
					{
						Console.WriteLine("\nThank you for visiting El Dorado Grand Resort. See you soon!");
						running = false;
					}
					break;
				case 9:
					if (signedInAccount != null)
					{
						LoyaltyMenu.ShowLoyaltyPoints(signedInAccount);
					}
					break;
				case 10:
					if (signedInAccount != null)
					{
						AccountSettingsMenu.Start(signedInAccount);
					}
					break;
				case 11:
					if (new AdminLogic().IsAdmin(signedInAccount))
					{
						AdminMenu.StartAdminMenu(signedInAccount);
					}
					else
					{
						AdminMenu.ShowFloorPlanNonAdmin();
					}
					break;
				case 12:
					Console.WriteLine("\nThank you for visiting El Dorado Grand Resort. See you soon!");
					running = false;
					break;
			}
		}
	}

	private static void ShowHomePage(AccountModel? signedInAccount)
	{
		ConsoleHelper.ClearScreen();
		Console.WriteLine(Border);
		Console.WriteLine("                 EL DORADO GRAND RESORT");
		Console.WriteLine("                 Your comfort, our pleasure");
		Console.WriteLine(Border);
		Console.WriteLine();
		Console.WriteLine(signedInAccount == null
			? "  Welcome! What would you like to know?"
			: $"  Welcome back, {signedInAccount.FirstName} {signedInAccount.LastName}!");
		Console.WriteLine();
	}

	private static void ShowAboutUs()
	{
		string information = string.Join("\n", new[]
		{
			"  Welcome to El Dorado Grand Resort.",
			"  Our resort is a relaxing destination for guests",
			"  looking for comfort, warm hospitality and a",
			"  memorable holiday.",
			"",
			"  Our team is here to make every stay special.",
			""
		});

		while (true)
		{
			int choice = ConsoleHelper.SelectionMenu(
				new List<string> { "Guest reviews", "Back to main menu" },
				"ABOUT US",
				information: information
			);

			if (choice != 0)
				return;

			ReviewMenu.ShowPublicReviews();
		}
	}

	private static void ShowPage(string title, string[] lines)
	{
		ConsoleHelper.ClearScreen();
		Console.WriteLine(Border);
		Console.WriteLine($"  EL DORADO GRAND RESORT  |  {title}");
		Console.WriteLine(Border);
		Console.WriteLine();

		foreach (string line in lines)
		{
			Console.WriteLine($"  {line}");
		}

		Console.WriteLine();
		Console.WriteLine(Border);
		Console.Write("  Press Enter to return to the home menu...");
		Console.ReadLine();
	}

	private static AccountModel? Login()
	{
		ConsoleHelper.ClearScreen();
		Console.WriteLine(Border);
		Console.WriteLine("  EL DORADO GRAND RESORT  |  LOGIN");
		Console.WriteLine(Border);
		Console.WriteLine();
		Console.Write("  Email address: ");
		string email = Console.ReadLine()?.Trim() ?? string.Empty;
		Console.Write("  Password: ");
		string password = Console.ReadLine() ?? string.Empty;
		Console.WriteLine();

		if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
		{
			Console.WriteLine("  Please enter both your email address and password.");
			ReturnPrompt();
			return null;
		}

		AccountModel? account = new AccountsLogic().CheckLogin(email, password);
		if (account == null)
		{
			Console.WriteLine("  Login failed. No account was found with that email and password.");
			ReturnPrompt();
			return null;
		}

		return account;
	}

	private static void ShowMemberHome(AccountModel account)
	{
		ConsoleHelper.ClearScreen();
		Console.WriteLine(Border);
		Console.WriteLine("  EL DORADO GRAND RESORT  |  YOUR HOME");
		Console.WriteLine(Border);
		Console.WriteLine();
		Console.WriteLine($"  You are now logged in as {account.FirstName} {account.LastName}.");
		Console.WriteLine($"  Email: {account.Email}");
		Console.WriteLine();
		Console.WriteLine("  Welcome to your resort homepage!");
		Console.WriteLine("  Discover our comfortable rooms, swimming pool,");
		Console.WriteLine("  restaurant and wellness facilities.");
		Console.WriteLine();
		Console.WriteLine(Border);
		Console.Write("  Press Enter to continue to the home menu...");
		Console.ReadLine();
	}

	private static void Register()
	{
		ConsoleHelper.ClearScreen();
		Console.WriteLine(Border);
		Console.WriteLine("  EL DORADO GRAND RESORT  |  REGISTER");
		Console.WriteLine(Border);
		Console.WriteLine();

		RegisterMenu.Register();
		
		ReturnPrompt();
	}


		

	private static void ReturnPrompt()
	{
		Console.WriteLine();
		Console.WriteLine(Border);
		Console.Write("  Press Enter to return to the home menu...");
		Console.ReadLine();
	}
}