using FinalProject1.Models;
using FinalProject1.Users;

namespace FinalProject1.Services;

internal class AdminPanelService
{
    private readonly AuthService authService;
    private readonly RolesService roleService;
    private readonly BankService bankService;

    /// <summary>
    /// Initializes a new instance of the AdminPanelService class.
    /// </summary>
    /// <param name="authService">The authentication service used by the admin panel.</param>
    /// <param name="roleService">The roles service used to manage role operations.</param>
    /// <param name="bankService">The bank service used to manage banking operations.</param>
    public AdminPanelService(AuthService authService,RolesService roleService,BankService bankService)
    {
        this.authService = authService;
        this.roleService = roleService;
        this.bankService = bankService;
    }
    /// <summary>
    /// Displays an interactive admin panel and handles administrative actions.
    /// </summary>
    /// <param name="transactionHistory">The bank transaction history available to the panel.</param>
    /// <param name="activeLoans">The active loans available to the panel.</param>
    /// <param name="currentAdmin">The username of the administrator using the panel.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public async Task ShowAdminPanel(List<string> transactionHistory,Dictionary<Guid, decimal> activeLoans,string currentAdmin)
    {

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n Admin Panel: ");
            Console.WriteLine("1. See All Users");
            Console.WriteLine("2. Manage Users");
            Console.WriteLine("3. See All Bank Cards");
            Console.WriteLine("4. See Bank History");
            Console.WriteLine("5. See All Loans");
            Console.WriteLine("6. Exit Admin Panel");

            Console.Write("Choose: ");
            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    ViewAllUsers();
                    break;

                case "2":
                    await ManageUsers(currentAdmin);
                    break;

                case "3":
                    await ViewAllCards();
                    break;

                case "4":
                    ViewBankHistory(transactionHistory);
                    break;

                case "5":
                    ViewAllLoans(activeLoans);
                    break;

                case "6":
                    running = false;
                    Console.WriteLine("Leaving Admin Panel...");
                    break;

                default:
                    Console.WriteLine("Invalid Option!");
                    break;
            }
        }
    }
    /// <summary>
    /// Displays all registered users with their ID, username, and assigned role.
    /// </summary>
    /// <remarks>Writes a message when no users are registered.</remarks>
    public void ViewAllUsers()
    {
        Console.WriteLine("\n All Users: ");

        var users = authService.users;

        if (users.Count == 0)
        {
            Console.WriteLine("No Users Found!");
            return;
        }

        foreach (var user in users)
        {
            UserRole role = roleService.GetRole(user.Username ?? "");

            Console.WriteLine("--------------------------------");
            Console.WriteLine($"ID: {user.Id}");
            Console.WriteLine($"Username: {user.Username}");
            Console.WriteLine($"Role: {role}");
        }
    }
    /// <summary>
    /// Changes an existing user's role or returns to the previous menu.
    /// </summary>
    /// <param name="currentAdmin">The username of the administrator performing the operation.</param>
    /// <returns>A task that represents the asynchronous role-management operation.</returns>
    public async Task ManageUsers(string currentAdmin)
    {
        Console.WriteLine("\n Manage Users: ");
        Console.WriteLine("1. Change User Role");
        Console.WriteLine("2. Back");

        Console.Write("Choose: ");
        string choice = Console.ReadLine() ?? "";

        switch (choice)
        {
            case "1":
                {
                    string username = ReadRequired("Enter Username: ");

                    var user = authService.users.FirstOrDefault(
                        u => u.Username == username);

                    if (user is null)
                    {
                        Console.WriteLine("User Not Found!");
                        break;
                    }

                    if (username.Equals(
                        currentAdmin,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("You Cannot Change Your Own Role!");
                        break;
                    }

                    Console.WriteLine("\nAvailable Roles:");
                    Console.WriteLine("0. Client");
                    Console.WriteLine("1. Admin");

                    if (!Enum.TryParse<UserRole>(
                        Console.ReadLine(), out UserRole newRole) ||
                        !Enum.IsDefined(newRole))
                    {
                        Console.WriteLine("Invalid Role!");
                        break;
                    }

                    bool updated = await roleService.SetRole(
                        username, newRole);

                    Console.WriteLine(updated
                        ? $"Successfully Changed {username}'s Role To {newRole}!"
                        : "Role Update Failed!");

                    break;
                }

            case "2":
                break;

            default:
                Console.WriteLine("Invalid Option!");
                break;
        }
    }
    /// <summary>
    /// Displays all bank cards and their details.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public async Task ViewAllCards()
    {
        Console.WriteLine("\n Every Bank Card: ");

        var cards = await bankService.GetAllCards();

        if (cards.Count == 0)
        {
            Console.WriteLine("No Bank Cards Found!");
            return;
        }

        foreach (BankCard card in cards)
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"Card ID: {card.Id}");
            Console.WriteLine($"Card Type: {card.GetType().Name}");
            Console.WriteLine($"Holder: {card.HolderName}");
            Console.WriteLine($"Card Number: {MaskCardNumber(card.CardNumber)}");
            Console.WriteLine($"Balance: {card.Balance}");
            Console.WriteLine($"Expiration: {card.ExpirationDate}");
        }
    }
    /// <summary>
    /// Displays the bank transaction history.
    /// </summary>
    /// <remarks>Displays a message when no transactions are available.</remarks>
    /// <param name="transactionHistory">The transaction records to display.</param>
    public void ViewBankHistory(List<string> transactionHistory)
    {
        Console.WriteLine("\n Bank History: ");

        if (transactionHistory.Count == 0)
        {
            Console.WriteLine("No Transactions Found!");
            return;
        }

        foreach (string transaction in transactionHistory)
        {
            Console.WriteLine(transaction);
        }
    }
    /// <summary>
    /// Displays all active loans and their remaining balances.
    /// </summary>
    /// <param name="activeLoans">The active loans, keyed by card ID and containing the remaining loan amount.</param>
    public void ViewAllLoans(Dictionary<Guid, decimal> activeLoans)
    {
        Console.WriteLine("\n Active Loans: ");

        if (activeLoans.Count == 0)
        {
            Console.WriteLine("No Active Loans!");
            return;
        }

        foreach (var loan in activeLoans)
        {
            Console.WriteLine($"Card ID: {loan.Key}");
            Console.WriteLine($"Remaining Loan: {loan.Value}");
            Console.WriteLine("--------------------------------");
        }
    }
    /// <summary>
    /// Reads a non-empty, trimmed string from the console.
    /// </summary>
    /// <param name="message">The prompt displayed before each input request.</param>
    /// <returns>The entered value with leading and trailing whitespace removed.</returns>
    private string ReadRequired(string message)
    {
        while (true)
        {
            Console.Write(message);
            string value = Console.ReadLine()?.Trim() ?? "";

            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            Console.WriteLine("Input Cannot Be Empty!");
        }
    }
    /// <summary>
    /// Masks a card number while preserving its final four characters.
    /// </summary>
    /// <param name="cardNumber">The card number to mask, or null.</param>
    /// <returns>The masked card number, or "Unavailable" when the card number is null or empty.</returns>
    private string MaskCardNumber(string? cardNumber)
    {
        if (string.IsNullOrEmpty(cardNumber))
        {
            return "Unavailable";
        }

        if (cardNumber.Length <= 4)
        {
            return new string('*', cardNumber.Length);
        }

        return new string('*', cardNumber.Length - 4)+ cardNumber[^4..];
    }
}
