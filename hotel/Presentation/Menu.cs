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
				"Our facilities"
			};

			int viewReservationsChoice = -1;
			int makeReservationChoice = -1;
			int roomServiceChoice = -1;
			int activitiesChoice = -1;
			int loyaltyChoice = -1;
			int accountSettingsChoice = -1;
			int roleMenuChoice = -1;
			int floorPlanChoice = -1;

			if (signedInAccount == null)
			{
				makeReservationChoice = options.Count;
				options.Add("Make a reservation (guest checkout)");

				viewReservationsChoice = options.Count;
				options.Add("Reservation overview (email + code)");
			}
			else if (signedInAccount.Role == "guest" || signedInAccount.Role == "resort_manager")
			{
				makeReservationChoice = options.Count;
				options.Add("Make a reservation");

				viewReservationsChoice = options.Count;
				options.Add("View my reservations");

				activitiesChoice = options.Count;
				options.Add("Activities");

				roomServiceChoice = options.Count;
				options.Add("Room Service");

				loyaltyChoice = options.Count;
				options.Add("Loyalty program");

				if (signedInAccount.Role == "resort_manager")
				{
					roleMenuChoice = options.Count;
					options.Add("Admin menu");
				}
			}
			else if (signedInAccount.Role == "receptionist")
			{
				roleMenuChoice = options.Count;
				options.Add("Receptionist menu");
			}
			else if (signedInAccount.Role == "service_staff")
			{
				roleMenuChoice = options.Count;
				options.Add("Service Staff menu");
			}
			else
			{
				floorPlanChoice = options.Count;
				options.Add("Floor plan");
			}

			int contactChoice = options.Count;
			options.Add("Contact us");

			int homeChoice = options.Count;
			options.Add(signedInAccount == null ? "Login" : "My home");

			if (signedInAccount?.Role == "guest" || signedInAccount?.Role == "resort_manager")
			{
				accountSettingsChoice = options.Count;
				options.Add("Account settings");
			}

			int registerOrLogoutChoice = options.Count;
			options.Add(signedInAccount == null ? "Register" : "Log out");

			int exitChoice = options.Count;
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
				default:
					if (choice == viewReservationsChoice)
					{
						if (signedInAccount == null)
						{
							ReservationOverview.LookupReservation();
						}
						else
						{
							ReservationPresentation.ShowReservations(signedInAccount);
						}
					}
					else if (choice == makeReservationChoice)
					{
						if (signedInAccount == null)
						{
							ReservationMenu.Start();
						}
						else
						{
							ReservationMenu.Start(signedInAccount);
						}
					}
					else if (choice == roomServiceChoice)
					{
						RoomService.Start(signedInAccount);
					}
					else if (choice == activitiesChoice)
					{
						ActivitiesMenu.Start(signedInAccount);
					}
					else if (choice == loyaltyChoice)
					{
						LoyaltyMenu.ShowLoyaltyPoints(signedInAccount);
					}
					else if (choice == accountSettingsChoice)
					{
						AccountSettingsMenu.Start(signedInAccount);
					}
					else if (choice == roleMenuChoice)
					{
						if (signedInAccount?.Role == "resort_manager")
						{
							AdminMenu.StartAdminMenu(signedInAccount);
						}
						else if (signedInAccount?.Role == "receptionist")
						{
							ReceptionistMenu.Start(signedInAccount);
						}
						else if (signedInAccount?.Role == "service_staff")
						{
							ServiceStaffMenu.Start(signedInAccount);
						}
					}
					else if (choice == floorPlanChoice)
					{
						AdminMenu.ShowFloorPlanNonAdmin();
					}
					else if (choice == contactChoice)
					{
						ShowPage("CONTACT US", new[]
						{
							"Our team will be happy to help you.",
							"",
							"Email:   info@eldoradograndresort.com",
							"Resort:  El Dorado Grand Resort",
							"Address:  123 Paradise Road, Beach City, Country",
							"Phone:   +1 (555) 123-4567"
						});
					}
					else if (choice == homeChoice)
					{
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
					}
					else if (choice == registerOrLogoutChoice)
					{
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
					}
					else if (choice == exitChoice)
					{
						Console.WriteLine("\nThank you for visiting El Dorado Grand Resort. See you soon!");
						running = false;
					}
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
