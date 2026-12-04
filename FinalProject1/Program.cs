#region

using FinalProject1.Models;
using FinalProject1.Services;
using FinalProject1.Users;

AuthService authService = new AuthService();
BankService bankService = new BankService();
RegistrationService registrationService = new RegistrationService();
RolesService roleService = new RolesService();
LoanService loanService = new LoanService();
AdminPanelService adminPanel = new AdminPanelService(authService,roleService,bankService, loanService);
GuestPanelService guestPanel = new GuestPanelService();
await roleService.SyncUsers(authService.users.Select(u => u.Username!));

BankCard? selectedCard = null;

List<ActivityRecord> transactionHistory = new();

void LogActivity(string username, string action)
{
    transactionHistory.Add(new ActivityRecord
    {
        Username = username,
        Action = action,
        Date = DateTime.Now
    });
}

bool isRunning = true;

string ReadText(string message)
{
    Console.Write(message);
    return Console.ReadLine() ?? "";
}

string ReadRequired(string message)
{
    while (true)
    {
        string value = ReadText(message).Trim();

        if (!string.IsNullOrWhiteSpace(value))
            return value;

        Console.WriteLine("Input Cannot Be Empty!");
    }
}
void ViewUserHistory(string username)
{
    Console.WriteLine("\n My Activity History: ");

    var history = transactionHistory
        .Where(x => x.Username == username)
        .OrderByDescending(x => x.Date)
        .ToList();

    if (history.Count == 0)
    {
        Console.WriteLine("No Activity Found!");
        return;
    }

    foreach (var activity in history)
    {
        Console.WriteLine("--------------------------------");
        Console.WriteLine($"Date: {activity.Date:dd/MM/yyyy HH:mm:ss}");
        Console.WriteLine($"Action: {activity.Action}");
    }
}
decimal ReadAmount(string message)
{
    while (true)
    {
        if (decimal.TryParse(
            ReadText(message),
            out decimal amount) && amount > 0)
        {
            return amount;
        }

        Console.WriteLine("Enter A Valid Positive Amount!");
    }
}

Guid ReadCardId(string message)
{
    while (true)
    {
        if (Guid.TryParse(
            ReadText(message),
            out Guid id))
        {
            return id;
        }

        Console.WriteLine("Invalid Card ID!");
    }
}

async Task ChooseCard(string username)
{
    var allCards = await bankService.GetAllCards();

    var cards = allCards
        .Where(c => string.Equals(
            c.HolderName,
            username,
            StringComparison.OrdinalIgnoreCase))
        .ToList();

    if (cards.Count == 0)
    {
        Console.WriteLine("You Don't Have Any Cards!");
        return;
    }

    Console.WriteLine("\n Your Cards:");

    foreach (var card in cards)
    {
        Console.WriteLine("--------------------------------");
        Console.WriteLine($"Card Type: {card.GetType().Name}");
        Console.WriteLine($"ID: {card.Id}");
        Console.WriteLine($"Number: {card.CardNumber}");
        Console.WriteLine($"Holder: {card.HolderName}");
        Console.WriteLine($"Balance: {card.Balance}");
    }

    Guid id = ReadCardId("Enter Card ID: ");

    selectedCard = cards.FirstOrDefault(c => c.Id == id);

    if (selectedCard is not null)
    {
        Console.WriteLine("Card Selected Successfully!");
        LogActivity(username, $"Selected Card: {id}");
    }
    else
    {
        Console.WriteLine("Card Not Found!");
    }
}
async Task AddCard(string username)
{
    Console.WriteLine("\nChoose Card Type:");
    Console.WriteLine("1. Debit Card");
    Console.WriteLine("2. Plus Card");
    Console.WriteLine("3. Credit Card");

    string type = ReadText("Choose: ");

    if (type != "1" && type != "2" && type != "3")
    {
        Console.WriteLine("Invalid Card Type!");
        return;
    }

    string pin = ReadRequired("Enter PIN: ");
    string number = ReadRequired("Enter Card Number: ");
    string holder = ReadRequired("Enter Holder Name: ");

    DateOnly expiration;

    while (!DateOnly.TryParse(
        ReadText("Enter Expiration Date (yyyy-MM-dd): "),
        out expiration) ||
        expiration <= DateOnly.FromDateTime(DateTime.Today))
    {
        Console.WriteLine("Invalid Expiration Date!");
    }

    decimal balance;

    while (true)
    {
        if (decimal.TryParse(
            ReadText("Enter Initial Balance: "),
            out balance) && balance >= 0)
        {
            break;
        }

        Console.WriteLine("Enter A Valid Balance!");
    }

    BankCard card;

    switch (type)
    {
        case "1":
            card = new DebitCard(
                pin, number, expiration, holder, balance);
            break;

        case "2":
            card = new PlusCard(
                pin, number, expiration, holder, balance);
            break;

        default:
            decimal limit = ReadAmount("Enter Credit Limit: ");

            card = new CreditCard(
                pin, number, expiration, holder, balance, limit);
            break;
    }

    await bankService.AddCard(card);

    LogActivity(
        username,
        $"Created Card: {card.Id}, Initial Balance: {balance:C}");

    Console.WriteLine("Card Added Successfully!");
}

async Task RemoveCard(string username)
{
    Guid id = ReadCardId("Enter Card ID To Remove: ");

    bool result = await bankService.RemoveCard(id);

    if (result)
    {
        if (selectedCard?.Id == id)
            selectedCard = null;

        LogActivity(username, $"Removed Card: {id}");

        Console.WriteLine("Card Removed Successfully!");
    }
    else
    {
        Console.WriteLine("Card Not Found!");
    }
}

bool CheckSelectedCard()
{
    if (selectedCard is null)
    {
        Console.WriteLine("Please Choose A Card First!");
        return false;
    }

    return true;
}

void RequestLoan(string username)
{
    if (!CheckSelectedCard())
        return;

    decimal amount = ReadAmount("Enter Loan Amount: ");

    int years;

    while (true)
    {
        if (int.TryParse(
            ReadText("Enter Loan Duration (Years): "),
            out years) && years > 0 && years <= 30)
        {
            break;
        }

        Console.WriteLine("Enter A Valid Duration (1-30 Years)!");
    }

    decimal income = ReadAmount(
        "Enter Your Monthly Income: ");

    Loan loan = loanService.CreateLoan(
        username,
        selectedCard!.Id,
        amount,
        years,
        income);

    Console.WriteLine("\n========== LOAN CALCULATION ==========");

    Console.WriteLine($"Loan ID: {loan.Id}");
    Console.WriteLine($"Requested Amount: {loan.Amount:C}");
    Console.WriteLine($"Duration: {loan.Years} Years");
    Console.WriteLine($"Interest Rate: {loan.InterestRate}%");
    Console.WriteLine($"Monthly Payment: {loan.MonthlyPayment:C}");
    Console.WriteLine($"Total Repayment: {loan.TotalRepayment:C}");

    Console.WriteLine(
        loan.IsGoodForUser()
            ? "This Loan Appears Affordable Based On Your Income."
            : "Warning! This Loan May Be Too Expensive For Your Income.");

    Console.WriteLine("\nLoan Request Submitted!");
    Console.WriteLine("Status: Pending Admin Approval.");

    LogActivity(
        username,
        $"Requested Loan: {amount:C}, Loan ID: {loan.Id}");
}

void ViewUserLoans(string username)
{
    var userLoans = loanService.GetUserLoans(username);

    if (userLoans.Count == 0)
    {
        Console.WriteLine("You Have No Loan Requests!");
        return;
    }

    Console.WriteLine("\n========== YOUR LOANS ==========");

    foreach (Loan loan in userLoans)
    {
        Console.WriteLine("--------------------------------");
        Console.WriteLine($"Loan ID: {loan.Id}");
        Console.WriteLine($"Card ID: {loan.CardId}");
        Console.WriteLine($"Amount: {loan.Amount:C}");
        Console.WriteLine($"Duration: {loan.Years} Years");
        Console.WriteLine($"Interest: {loan.InterestRate}%");
        Console.WriteLine($"Monthly Payment: {loan.MonthlyPayment:C}");
        Console.WriteLine($"Total Repayment: {loan.TotalRepayment:C}");
        Console.WriteLine($"Remaining: {loan.RemainingAmount:C}");
        Console.WriteLine($"Status: {loan.Status}");
        Console.WriteLine(
            $"Requested: {loan.RequestedAt:dd/MM/yyyy HH:mm:ss}");

        if (loan.DecisionAt.HasValue)
        {
            Console.WriteLine(
                $"Decision Date: {loan.DecisionAt:dd/MM/yyyy HH:mm:ss}");

            Console.WriteLine($"Reviewed By: {loan.ReviewedBy}");
            Console.WriteLine($"Admin Comment: {loan.AdminComment}");
        }

        if (loan.Status == LoanStatus.Accepted &&
            loan.RemainingAmount == 0)
        {
            Console.WriteLine("Loan Fully Paid!");
        }
    }

    Console.WriteLine("--------------------------------");
}

void RepayLoan(string username)
{
    if (!CheckSelectedCard())
        return;

    var userLoans = loanService.GetUserLoans(username)
        .Where(l =>
            l.CardId == selectedCard!.Id &&
            l.Status == LoanStatus.Accepted &&
            l.RemainingAmount > 0)
        .ToList();

    if (userLoans.Count == 0)
    {
        Console.WriteLine("No Accepted Loans For This Card!");
        return;
    }

    Console.WriteLine("\nYour Accepted Loans:");

    foreach (Loan loan in userLoans)
    {
        Console.WriteLine("--------------------------------");
        Console.WriteLine($"Loan ID: {loan.Id}");
        Console.WriteLine($"Remaining: {loan.RemainingAmount:C}");
    }

    Console.Write("Enter Loan ID: ");

    if (!Guid.TryParse(Console.ReadLine(), out Guid loanId))
    {
        Console.WriteLine("Invalid Loan ID!");
        return;
    }

    Loan? selectedLoan = userLoans.FirstOrDefault(
        l => l.Id == loanId);

    if (selectedLoan is null)
    {
        Console.WriteLine("Loan Not Found!");
        return;
    }

    decimal amount = ReadAmount("Enter Repayment Amount: ");

    if (amount > selectedLoan.RemainingAmount)
    {
        Console.WriteLine("Amount Exceeds Remaining Loan!");
        return;
    }

    if (selectedCard!.Balance < amount)
    {
        Console.WriteLine("Insufficient Balance!");
        return;
    }

    bool success = loanService.RepayLoan(loanId, amount);

    if (!success)
    {
        Console.WriteLine("Loan Repayment Failed!");
        return;
    }

    selectedCard.Balance -= amount;

    LogActivity(
        username,
        $"Loan Repayment: {amount:C}, Loan ID: {loanId}");

    Console.WriteLine("Loan Payment Successful!");
    Console.WriteLine(
        $"Remaining Loan: {selectedLoan.RemainingAmount:C}");

    if (selectedLoan.RemainingAmount == 0)
        Console.WriteLine("Congratulations! Loan Fully Paid!");
}

while (isRunning)
{
    Console.WriteLine("\n Auth Menu: ");
    Console.WriteLine("0. Login As Guest");
    Console.WriteLine("1. Register");
    Console.WriteLine("2. Login");
    Console.WriteLine("3. Exit");

    string choice = ReadText("Choose an option: ");

    switch (choice)
    {
        case "0":
            {
                guestPanel.ShowGuestPanel();

                break;
            }
        case "1":
            {
                string username;
                while (true)
                {
                    username = ReadText("Enter Username: ").Trim();

                    if (string.IsNullOrWhiteSpace(username) || username.Length < 5)
                    {
                        Console.WriteLine("Username Can't Be Null Or WhiteSpace!");
                        Console.WriteLine("Username Must Be At Least 5 Characters Long!");
                        continue;
                    }

                    break;
                }

                string email;

                while (true)
                {
                    email = ReadText("Enter Email: ").Trim();

                    if (string.IsNullOrWhiteSpace(email) || !email.Contains("@") || email.Length < 10)
                    {
                        Console.WriteLine("Email Can't Be Null Or WhiteSpace!");
                        Console.WriteLine("Email Must Be Contain '@' Symbol!");
                        Console.WriteLine("Email Must Be At Least 10 Characters Long!");
                        continue;
                    }

                    break;
                }

                string phonenumber;

                while (true)
                {
                    phonenumber = ReadText("Enter Phone Number: ").Trim();

                    if (string.IsNullOrWhiteSpace(phonenumber) || phonenumber.Length < 10)
                    {
                        Console.WriteLine("Phone Number Can't Be Null Or WhiteSpace!");
                        Console.WriteLine("Phone Number Must Be At Least 10 Characters Long!");
                        continue;
                    }

                    break;
                }

                int zipcode;

                while (true)
                {
                    if (!int.TryParse(ReadText("Enter ZIP Code: "), out zipcode) || zipcode < 3)
                    {
                        Console.WriteLine("ZIP Code Must Be A Valid Number And At Least 3 Characters Long!");
                        continue;
                    }

                    break;
                }

                string password;

                while (true)
                {
                    password = ReadText("Enter Password: ");

                    if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
                    {
                        Console.WriteLine("Password Must Be At Least 8 Characters Long!");
                        continue;
                    }

                    break;
                }

                Console.WriteLine("Choose Gender: 1. Male, 2. Female, 3. Other");

                Genders gender;

                while (!Enum.TryParse(ReadText("Enter Gender: "), out gender) || !Enum.IsDefined(gender))
                {
                    Console.WriteLine("Invalid Gender, Choose Gender!");
                }

                DateOnly birthDate;

                while (!DateOnly.TryParse(ReadText("Enter Birth Date (yyyy-MM-dd): "), out birthDate) || birthDate >= DateOnly.FromDateTime(DateTime.Today))
                {
                    Console.WriteLine("Invalid Birth Date!");
                }

                string address;

                while (true)
                {
                    address = ReadText("Enter Address: ").Trim();

                    if (string.IsNullOrWhiteSpace(address) || address.Length < 2)
                    {
                        Console.WriteLine("Address Can't Be Null Or WhiteSpace!");
                        continue;
                    }

                    break;
                }

                Country country;

                Console.WriteLine("Enter Country (e.g. Georgia): ");

                while (!Enum.TryParse(ReadText("Enter Country: "), true, out country) || !Enum.IsDefined(country))
                {
                    Console.WriteLine("Invalid Country!");
                }

                int age = DateTime.Today.Year - birthDate.Year;

                bool registered = await registrationService.Register(
                    username, email, phonenumber, zipcode, age,
                    password, gender, birthDate, address, country);

                if (registered)
                {
                    bool loginCreated = await authService.Register(username, password);

                    if (loginCreated)
                    {
                        bool roleCreated = await roleService.AddRole(username);

                        if (roleCreated)
                        {
                            Console.WriteLine("Registration Successful!");
                            Console.WriteLine("Your Role: Client");
                        }
                        else
                        {
                            Console.WriteLine("Role Already Exists!");
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Registration Failed!");
                }

                break;
            }
        case "2":
            {
                string username = ReadText("Enter Username: ");
                string password = ReadText("Enter Password: ");

                var user = await authService.GetUserAccount(username, password);

                if (user is null)
                {
                    Console.WriteLine("Invalid Username or Password!");
                    break;
                }

                Console.WriteLine("Login Successful!");

                UserRole userRole = roleService.GetRole(username);

                Console.WriteLine($"Your Role: {userRole}");

                bool loggedIn = true;

                while (loggedIn)
                {
                    Console.WriteLine("\n Bank Menu: ");
                    Console.WriteLine("1. Add Card");
                    Console.WriteLine("2. Remove Card");
                    Console.WriteLine("3. Choose Card");
                    Console.WriteLine("4. Check Card Details");
                    Console.WriteLine("5. Check Card Expiration Date");
                    Console.WriteLine("6. Deposit");
                    Console.WriteLine("7. Withdraw");
                    Console.WriteLine("8. Payment");
                    Console.WriteLine("9. Transfer");
                    Console.WriteLine("10. Check Plus Points");
                    Console.WriteLine("11. Loan Request");
                    Console.WriteLine("12. See Active Loans");
                    Console.WriteLine("13. Pay Any Loan");
                    Console.WriteLine("14. Check Balance");
                    Console.WriteLine("15. Check Bank History");
                    Console.WriteLine("16. Update Account");
                    Console.WriteLine("17. Delete Account");
                    Console.WriteLine("18. Logout");

                    string userChoice = ReadText("Choose an option: ");

                    switch (userChoice)
                    {
                        case "0":
                            if (roleService.IsAdmin(username))
                            {
                                await adminPanel.ShowAdminPanel(transactionHistory, username);
                            }
                            else
                            {
                                Console.WriteLine("Invalid Option!");
                            }
                            break;
                        case "1":
                            await AddCard(username);
                            break;
                        case "2":
                            await RemoveCard(username);
                            break;
                        case "3":
                            await ChooseCard(username);
                            break;
                        case "4":
                            if (CheckSelectedCard())
                                selectedCard!.Print();
                            break;
                        case "5":
                            if (!CheckSelectedCard())
                                break;

                            Console.WriteLine(
                                $"Expiration Date: {selectedCard!.ExpirationDate}");

                            Console.WriteLine(
                                selectedCard.ExpirationDate <
                                DateOnly.FromDateTime(DateTime.Today)
                                    ? "Card Expired!"
                                    : "Card Is Not Expired!");

                            LogActivity(
                                username,
                                $"Checked Card Expiration: {selectedCard.Id}");
                            break;
                        case "6":
                            if (!CheckSelectedCard())
                                break;

                            decimal depositAmount = ReadAmount("Deposit Amount: ");

                            bool depositSuccess = await bankService.Deposit(
                                selectedCard!.Id,
                                depositAmount);

                            if (depositSuccess)
                            {
                                LogActivity(username,
                                    $"Deposit: {depositAmount:C}, Card: {selectedCard.Id}");

                                Console.WriteLine("Deposit Successful!");
                            }

                            break;
                        case "7":
                            if (!CheckSelectedCard())
                                break;

                            decimal Withdrawamount = ReadAmount("Withdraw Amount: ");

                            bool Withdrawsuccess = await bankService.Withdraw(
                                selectedCard!.Id,
                                Withdrawamount);

                            if (Withdrawsuccess)
                            {
                                LogActivity(
                                    username,
                                    $"Withdraw: {Withdrawamount:C}, Card: {selectedCard.Id}");

                                Console.WriteLine("Withdrawal Successful!");
                            }
                            break;
                        case "8":
                            if (!CheckSelectedCard())
                                break;

                            decimal Paymentamount = ReadAmount("Payment Amount: ");

                            bool Paymentsuccess = await bankService.Payment(selectedCard!.Id, Paymentamount);

                            if (Paymentsuccess)
                            {
                                LogActivity(
                                    username,
                                    $"Payment: {Paymentamount:C}, Card: {selectedCard.Id}");

                                Console.WriteLine("Payment Successful!");
                            }
                            break;
                        case "9":
                            if (!CheckSelectedCard())
                                break;

                            decimal transferAmount = ReadAmount(
                                "Enter Transfer Amount: ");

                            Guid targetCardId = ReadCardId(
                                "Enter Destination Card ID: ");

                            bool success = await bankService.Transfer(selectedCard!.Id, targetCardId, transferAmount);

                            if (success)
                            {
                                LogActivity(
                                    username,
                                    $"Transfer: {transferAmount:C}, From: {selectedCard.Id}, To: {targetCardId}");

                                Console.WriteLine("Transfer Successful!");
                            }

                            break;
                        case "10":
                            if (CheckSelectedCard())
                            {
                                if (selectedCard is PlusCard plusCard)
                                {
                                    Console.WriteLine($"Your Plus Points: {plusCard.PlusPoints}");
                                }
                                else
                                {
                                    Console.WriteLine("This Is Not A Plus Card!");
                                }
                            }
                            break;
                        case "11":
                            RequestLoan(username);
                            break;
                        case "12":
                            ViewUserLoans(username);
                            break;
                        case "13":
                            RepayLoan(username);
                            break;
                        case "14":
                            if (CheckSelectedCard())
                            {
                                Console.WriteLine($"Current Balance: {selectedCard!.Balance}");
                            }
                            break;
                        case "15":
                            ViewUserHistory(username);
                            break;
                        case "16":
                            {
                                string newPassword = ReadText(
                                    "Enter New Password: ");

                                if (string.IsNullOrWhiteSpace(newPassword) ||
                                    newPassword.Length < 8)
                                {
                                    Console.WriteLine(
                                        "Password Must Be At Least 8 Characters!");
                                    break;
                                }

                                bool updated = await authService.UpdateAccount(
                                    username,
                                    newPassword);

                                Console.WriteLine(
                                    updated
                                        ? "Password Updated Successfully!"
                                        : "Account Update Failed!");

                                if (updated)
                                {
                                    LogActivity(
                                        username,
                                        "Updated Account Password");
                                }

                                break;
                            }
                        case "17":
                            Console.Write("Are You Sure You Want To Delete Your Account? (yes/no): ");

                            string confirmation = ReadText("").Trim();

                            if (!confirmation.Equals(
                                "yes",
                                StringComparison.OrdinalIgnoreCase))
                            {
                                Console.WriteLine("Account Deletion Cancelled!");
                                break;
                            }

                            bool deleted = await authService.DeleteAccount(
                                username);

                            if (deleted)
                            {
                                LogActivity(
                                    username,
                                    "Deleted Account");

                                Console.WriteLine("Account Deleted!");

                                loggedIn = false;
                                selectedCard = null;
                            }
                            else
                            {
                                Console.WriteLine("User Not Found!");
                            }

                            break;
                        case "18":
                            {
                            LogActivity(username, "Logged Out");
                            loggedIn = false;
                            selectedCard = null;
                            Console.WriteLine("Logged Out!");
                            break;
                            }

                        default:
                            Console.WriteLine("Invalid Choice! Try Again.");
                            break;
                    }
                }

                break;
            }

        case "3":
            isRunning = false;
            Console.WriteLine("Exited!");
            break;

        default:
            Console.WriteLine("Invalid Choice! Try Again.");
            break;
    }
}


#endregion