using FinalProject1.Models;
using FinalProject1.UsersInterface;

namespace FinalProject1.Services;

internal class SessionService : SessionInterface
{
    private SignIn? CurrentUser = null;
    private AuthService authService;

    public bool IsLoggedIn 
    {
        get
        {
            if(CurrentUser is not null)
            {
                return true;
            }
            return false;
        }
    }
    public SessionService()
    {
        authService = new AuthService();
    }
    public bool Login(string username, string password)
    {
        SignIn? user = authService.GetUserAccount(username, password);
        if (user is not null)
        {
            CurrentUser = user;
            return true;
        }
        return false;
    }
    public bool LogOut()
    {
        try
        {
            if (IsLoggedIn)
            {
                CurrentUser = null;
                return true;
            }
            Console.WriteLine("No User Is Currently Logged In");
            return false;
        }
        catch(NullReferenceException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            return false;
        }
    }

    Task<bool> SessionInterface.Login(string username, string password)
    {
        throw new NotImplementedException();
    }

    Task<bool> SessionInterface.LogOut()
    {
        throw new NotImplementedException();
    }
}