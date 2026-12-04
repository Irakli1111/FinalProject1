using FinalProject1.Models;
using FinalProject1.Users;

namespace FinalProject1.Services;

internal class AdminPanelService
{
    private readonly AuthService authService;
    private readonly RolesService roleService;
    private readonly BankService bankService;

    private readonly LoanService loanService;

    /// <summary>
    /// Initializes a new instance of the AdminPanelService class.
    /// </summary>
    /// <param name="authService">The authentication service used by the admin panel.</param>
    /// <param name="roleService">The roles service used to manage role operations.</param>
    /// <param name="bankService">The bank service used to manage banking operations.</param>
    /// <param name="loanService">The loan service used to manage loan operations.</param>
    public AdminPanelService(AuthService authService,RolesService roleService,BankService bankService, LoanService loanService)
    {
        this.authService = authService;
        this.roleService = roleService;
        this.bankService = bankService;
        this.loanService = loanService;
    }
    /// <summary>
    /// Displays an interactive admin panel and handles administrative actions.
    /// </summary>
    /// <param name="transactionHistory">The bank transaction history available to the panel.</param>
    /// <param name="activeLoans">The active loans available to the panel.</param>
    /// <param name="currentAdmin">The username of the administrator using the panel.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public async Task ShowAdminPanel(List<ActivityRecord> transactionHistory, string currentAdmin)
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
            Console.WriteLine("6. See Reports");
            Console.WriteLine("7. Exit Admin Panel");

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
                    ViewAllLoans();
                    await ManageLoans(currentAdmin);
                    break;

                case "6":
                    ViewReports(transactionHistory);
                    break;

                case "7":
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
    /// Displays a report of activities recorded during the previous month.
    /// </summary>
    /// <remarks>Activities are grouped by username and date, with each date's activities ordered
    /// chronologically.</remarks>
    /// <param name="history">The activity records to include in the monthly report.</param>
    public void ViewReports(List<ActivityRecord> history)
    {
        Console.WriteLine("\n Monthly Reports: ");

        DateTime oneMonthAgo = DateTime.Now.AddMonths(-1);

        var recentActivities = history
            .Where(x => x.Date >= oneMonthAgo &&
                        x.Date <= DateTime.Now)
            .OrderByDescending(x => x.Date)
            .ToList();

        if (recentActivities.Count == 0)
        {
            Console.WriteLine("No Activities During The Last Month!");
            return;
        }

        var groupedActivities = recentActivities
            .GroupBy(x => x.Username);

        foreach (var userGroup in groupedActivities)
        {
            Console.WriteLine("\n---------------------------------------");
            Console.WriteLine($"Username: {userGroup.Key}");

            foreach (var dayGroup in userGroup.GroupBy(
                x => x.Date.Date).OrderByDescending(x => x.Key))
            {
                Console.WriteLine(
                    $"\nDate: {dayGroup.Key:dd/MM/yyyy}");

                foreach (var activity in dayGroup.OrderBy(x => x.Date))
                {
                    Console.WriteLine(
                        $"{activity.Date:HH:mm:ss} - {activity.Action}");
                }
            }
        }

        Console.WriteLine("\n End Of The Report.");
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
    public void ViewBankHistory(List<ActivityRecord> transactionHistory)
    {
        Console.WriteLine("\n Bank History: ");

        if (transactionHistory.Count == 0)
        {
            Console.WriteLine("No Transactions Found!");
            return;
        }

        foreach (ActivityRecord transaction in transactionHistory)
        {
            Console.WriteLine(transaction);
        }
    }
    /// <summary>
    /// Displays all loan requests and their details.
    /// </summary>
    public void ViewAllLoans()
    {
        Console.WriteLine("\nAll Loans:");

        if (loanService.Loans.Count == 0)
        {
            Console.WriteLine("No Loan Requests Found!");
            return;
        }

        foreach (Loan loan in loanService.Loans)
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"Loan ID: {loan.Id}");
            Console.WriteLine($"Username: {loan.Username}");
            Console.WriteLine($"Card ID: {loan.CardId}");
            Console.WriteLine($"Amount: {loan.Amount:C}");
            Console.WriteLine($"Duration: {loan.Years} Years");
            Console.WriteLine($"Interest: {loan.InterestRate}%");
            Console.WriteLine($"Monthly Payment: {loan.MonthlyPayment:C}");
            Console.WriteLine($"Total Repayment: {loan.TotalRepayment:C}");
            Console.WriteLine($"Remaining: {loan.RemainingAmount:C}");
            Console.WriteLine($"Status: {loan.Status}");
            Console.WriteLine($"Requested: {loan.RequestedAt}");

            if (loan.DecisionAt.HasValue)
            {
                Console.WriteLine($"Decision Date: {loan.DecisionAt}");
                Console.WriteLine($"Reviewed By: {loan.ReviewedBy}");
                Console.WriteLine($"Comment: {loan.AdminComment}");
            }
        }
    }
    /// <summary>
    /// Displays pending loans and allows an administrator to accept, reject, or keep a loan pending.
    /// </summary>
    /// <param name="currentAdmin">The administrator responsible for the loan review.</param>
    /// <returns>A task that represents the asynchronous loan management operation.</returns>
    public async Task ManageLoans(string currentAdmin)
    {
        ViewAllLoans();

        Console.Write("\nEnter Loan ID: ");

        if (!Guid.TryParse(Console.ReadLine(), out Guid id))
        {
            Console.WriteLine("Invalid Loan ID!");
            return;
        }

        Loan? loan = loanService.Loans.FirstOrDefault(l => l.Id == id);

        if (loan is null)
        {
            Console.WriteLine("Loan Not Found!");
            return;
        }

        if (loan.Status != LoanStatus.Pending)
        {
            Console.WriteLine("This Loan Has Already Been Reviewed!");
            return;
        }

        Console.WriteLine("\n1. Accept Loan");
        Console.WriteLine("2. Reject Loan");
        Console.WriteLine("3. Keep Pending");

        Console.Write("Choose: ");
        string choice = Console.ReadLine() ?? "";

        Console.Write("Admin Comment: ");
        string comment = Console.ReadLine() ?? "";

        switch (choice)
        {
            case "1":
                {
                    bool funded = await bankService.LoanRequest(
                        loan.CardId,
                        loan.Amount);

                    if (!funded)
                    {
                        Console.WriteLine("Loan Funding Failed!");
                        return;
                    }

                    bool accepted = loanService.ApproveLoan(
                        loan.Id,
                        currentAdmin,
                        comment);

                    if (accepted)
                    {
                        Console.WriteLine("Loan Accepted Successfully!");
                    }

                    break;
                }

            case "2":
                {
                    loanService.RejectLoan(
                        loan.Id,
                        currentAdmin,
                        comment);

                    Console.WriteLine("Loan Rejected!");
                    break;
                }

            case "3":
                {
                    loanService.SetPending(
                        loan.Id,
                        currentAdmin,
                        comment);

                    Console.WriteLine("Loan Remains Pending!");
                    break;
                }

            default:
                Console.WriteLine("Invalid Option!");
                break;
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
