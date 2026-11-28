#region
using FinalProject1.Services;

AuthService authService = new AuthService();

bool isRunning = true;

while (isRunning)
{
    Console.WriteLine("1. Register");
    Console.WriteLine("2. Login");
    Console.WriteLine("3. Delete Account");
    Console.WriteLine("4. Exit");
    Console.Write("Choose an option: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.Write("Enter Username: ");
            string username = Console.ReadLine() ?? "";

            Console.Write("Enter Password: ");
            string password = Console.ReadLine() ?? "";

            bool registered = await authService.Register(username, password);

            Console.WriteLine(registered? "Registration Successful!" : "Registration Failed!");

            break;

        case "2":
            Console.Write("Enter Username: ");
            string loginUsername = Console.ReadLine() ?? "";

            Console.Write("Enter Password: ");
            string loginPassword = Console.ReadLine() ?? "";

            var user = authService.GetUserAccount(loginUsername, loginPassword);

            if (user is not null)
                Console.WriteLine("Login Successful!");
            else
            {
                Console.WriteLine("Invalid Username or Password!");
            }
            break;

        case "3":
            Console.Write("Enter Username: ");
            string deleteUsername = Console.ReadLine() ?? "";
            bool deleted = await authService.DeleteAccount(deleteUsername);
            Console.WriteLine(deleted? "Account Deleted!" : "User Not Found!");
            break;

        case "4":
            isRunning = false;
            Console.WriteLine("Goodbye!");
            break;

        default:
            Console.WriteLine("Invalid Choice! Try Again.");
            break;
    }
}

#endregion