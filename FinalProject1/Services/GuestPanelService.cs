using FinalProject1.UsersInterface;

namespace FinalProject1.Services;

internal class GuestPanelService : GuestPanelInterface
{
    /// <summary>
    /// Displays an interactive guest panel for viewing the welcome message or available banking services.
    /// </summary>
    /// <remarks>The panel remains active until the guest selects the exit option.</remarks>
    public void ShowGuestPanel()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n Guest Panel: ");
            Console.WriteLine("1. View Welcome Message");
            Console.WriteLine("2. View Available Services");
            Console.WriteLine("3. Exit Guest Panel");

            Console.Write("Choose: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    Console.WriteLine("Welcome to Our Bank!");
                    break;

                case "2":
                    Console.WriteLine("Available Banking Services.");
                    break;

                case "3":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid Option!");
                    break;
            }
        }
    }
}
