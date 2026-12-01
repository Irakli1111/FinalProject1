#region

using FinalProject1.Models;
using FinalProject1.Services;
using FinalProject1.Users;

AuthService authService = new AuthService();
BankService bankService = new BankService();
RegistrationService registrationService = new RegistrationService();
RolesService roleService = new RolesService();
AdminPanelService adminPanel = new AdminPanelService(authService,roleService,bankService);
GuestPanelService guestPanel = new GuestPanelService();
await roleService.SyncUsers(authService.users.Select(u => u.Username!));

BankCard? selectedCard = null;

List<string> transactionHistory = new();
Dictionary<Guid, decimal> activeLoans = new();

bool isRunning = true;

string ReadText(string message)
{
    Console.Write(message);
    return Console.ReadLine() ?? "";
}

decimal ReadAmount(string message)
{
    while (true)
    {
        if (decimal.TryParse(ReadText(message), out decimal amount)&& amount > 0)
        {
            return amount;
        }

        Console.WriteLine("Enter a valid positive amount!");
    }
}

Guid ReadCardId(string message)
{
    while (true)
    {
        if (Guid.TryParse(ReadText(message), out Guid id))
        {
            return id;
        }

        Console.WriteLine("Invalid Card ID!");
    }
}

async Task ChooseCard()
{
    var cards = await bankService.GetAllCards();

    if (cards.Count == 0)
    {
        Console.WriteLine("You Don't Have Any Cards!");
        return;
    }

    Console.WriteLine("\nYour Cards:");

    foreach (var card in cards)
    {
        Console.WriteLine($"Card Type: {card.GetType().Name}, ID: {card.Id}, Number: {card.CardNumber}, Holder: {card.HolderName}, Balance: {card.Balance}");
    }

    Guid id = ReadCardId("Enter Card ID: ");

    selectedCard = await bankService.GetCardById(id);

    Console.WriteLine(selectedCard is not null? "Card Selected Successfully!": "Card Not Found!");
}

async Task AddCard()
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

    string pin = ReadText("Enter PIN: ");
    string number = ReadText("Enter Card Number: ");
    string holder = ReadText("Enter Holder Name: ");

    DateOnly expiration;

    while (!DateOnly.TryParse(
        ReadText("Enter Expiration Date (yyyy-MM-dd): "),
        out expiration))
    {
        Console.WriteLine("Invalid Date!");
    }

    decimal balance = 0;

    while (true)
    {
        if (decimal.TryParse(ReadText("Enter Initial Balance: "), out balance)&& balance >= 0)
            break;

        Console.WriteLine("Enter a valid balance!");
    }

    BankCard card;

    switch (type)
    {
        case "1":
            card = new DebitCard(pin, number, expiration, holder, balance);
            break;
        case "2":
            card = new PlusCard(pin, number, expiration, holder, balance);
            break;
        default:
            decimal limit = ReadAmount("Enter Credit Limit: ");
            card = new CreditCard(pin, number, expiration, holder, balance, limit);
            break;
    }

    await bankService.AddCard(card);

    transactionHistory.Add($"Card Created: {card.Id}, Initial Balance: {balance}");
}

async Task RemoveCard()
{
    Guid id = ReadCardId("Enter Card ID to Remove: ");

    bool result = await bankService.RemoveCard(id);

    if (result)
    {
        if (selectedCard?.Id == id)
        {
            selectedCard = null;
        }

        activeLoans.Remove(id);

        transactionHistory.Add($"Card Removed: {id}");
    }
}

bool CheckSelectedCard()
{
    if (selectedCard is null)
    {
        Console.WriteLine("Please Choose a Card First!");
        return false;
    }

    return true;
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
                                await adminPanel.ShowAdminPanel(
                                    transactionHistory,
                                    activeLoans,
                                    username);
                            }
                            else
                            {
                                Console.WriteLine("Invalid Option!");
                            }
                            break;
                        case "1":
                            await AddCard();
                            break;
                        case "2":
                            await RemoveCard();
                            break;
                        case "3":
                            await ChooseCard();
                            break;
                        case "4":
                            if (CheckSelectedCard())
                                selectedCard!.Print();
                            break;
                        case "5":
                            if (CheckSelectedCard())
                            {
                                Console.WriteLine($"Expiration Date: {selectedCard!.ExpirationDate}");

                                Console.WriteLine(selectedCard.ExpirationDate < DateOnly.FromDateTime(DateTime.Today)? "Card Expired!" : "Card Is Not Expired!");
                            }
                            break;
                        case "6":
                            if (CheckSelectedCard())
                            {
                                decimal amount = ReadAmount("Deposit Amount: ");

                                bool success = await bankService.Deposit(selectedCard!.Id, amount);

                                if (success)
                                {
                                    transactionHistory.Add($"Deposit: {amount}, Card: {selectedCard.Id}");
                                }
                            }
                            break;
                        case "7":
                            if (CheckSelectedCard())
                            {
                                decimal amount = ReadAmount("Withdraw Amount: ");

                                bool success = await bankService.Withdraw(selectedCard!.Id, amount);

                                if (success)
                                {
                                    transactionHistory.Add($"Withdraw: {amount}, Card: {selectedCard.Id}");
                                }
                            }
                            break;
                        case "8":
                            if (CheckSelectedCard())
                            {
                                decimal amount = ReadAmount("Payment Amount: ");

                                bool success = await bankService.Payment(selectedCard!.Id, amount);

                                if (success)
                                {
                                    transactionHistory.Add($"Payment: {amount}, Card: {selectedCard.Id}");
                                }
                            }
                            break;
                        case "9":
                            if (!CheckSelectedCard())
                                break;

                            decimal transferAmount = ReadAmount("Enter Transfer Amount: ");

                            Guid targetCardId = ReadCardId("Enter Destination Card ID: ");

                            bool transferSuccess = await bankService.Transfer(
                                selectedCard!.Id,
                                targetCardId,
                                transferAmount);

                            if (transferSuccess)
                            {
                                transactionHistory.Add(
                                    $"Transfer: {transferAmount}, From: {selectedCard.Id}, To: {targetCardId}");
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
                            if (CheckSelectedCard())
                            {
                                decimal amount = ReadAmount("Loan Amount: ");

                                bool success = await bankService.LoanRequest(selectedCard!.Id, amount);

                                if (success)
                                {
                                    if (!activeLoans.ContainsKey(selectedCard.Id))
                                    {
                                        activeLoans[selectedCard.Id] = 0;
                                    }

                                    activeLoans[selectedCard.Id] += amount;

                                    transactionHistory.Add($"Loan Received: {amount}, Card: {selectedCard.Id}");
                                }
                            }
                            break;
                        case "12":
                            if (activeLoans.Count == 0)
                            {
                                Console.WriteLine("No Active Loans!");
                            }
                            else
                            {
                                foreach (var loan in activeLoans)
                                {
                                    Console.WriteLine($"Card ID: {loan.Key}, Loan Amount: {loan.Value}");
                                }
                            }
                            break;
                        case "13":
                            if (CheckSelectedCard())
                            {
                                if (!activeLoans.TryGetValue(selectedCard!.Id, out decimal loan) || loan <= 0)
                                {
                                    Console.WriteLine("No Active Loan For This Card!");
                                    break;
                                }

                                Console.WriteLine($"Remaining Loan: {loan}");

                                decimal amount = ReadAmount("Enter Repayment Amount: ");

                                if (amount > loan)
                                {
                                    Console.WriteLine("Amount Exceeds Remaining Loan!");
                                    break;
                                }

                                if (selectedCard.Balance < amount)
                                {
                                    Console.WriteLine("Insufficient Balance!");
                                    break;
                                }

                                selectedCard.Balance -= amount;
                                activeLoans[selectedCard.Id] -= amount;

                                if (activeLoans[selectedCard.Id] == 0)
                                {
                                    activeLoans.Remove(selectedCard.Id);
                                }

                                transactionHistory.Add($"Loan Repayment: {amount}, Card: {selectedCard.Id}");

                                Console.WriteLine("Loan Payment Successful!");
                            }
                            break;
                        case "14":
                            if (CheckSelectedCard())
                            {
                                Console.WriteLine($"Current Balance: {selectedCard!.Balance}");
                            }
                            break;
                        case "15":
                            if (transactionHistory.Count == 0)
                            {
                                Console.WriteLine("No Transaction History!");
                            }
                            else
                            {
                                Console.WriteLine("\n Bank History: ");

                                foreach (string transaction in transactionHistory)
                                {
                                    Console.WriteLine(transaction);
                                }
                            }
                            break;
                        case "16":
                            {
                                string newPassword = ReadText("Enter New Password: ");

                                bool updated = await authService.UpdateAccount( username, newPassword);

                                Console.WriteLine(updated? "Password Updated Successfully!" : "Account Update Failed!");

                                break;
                            }
                        case "17":
                            {
                                bool deleted = await authService.DeleteAccount(username);

                                Console.WriteLine(deleted? "Account Deleted!": "User Not Found!");

                                if (deleted)
                                {
                                    loggedIn = false;
                                    selectedCard = null;
                                }

                                break;
                            }
                        case "18":
                            loggedIn = false;
                            selectedCard = null;
                            Console.WriteLine("Logged Out!");
                            break;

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