namespace FinalProject1.UsersInterface;

internal interface SessionInterface
{
    bool IsLoggedIn { get; }

    Task<bool> Login(string username, string password);

    Task<bool> LogOut();
}
