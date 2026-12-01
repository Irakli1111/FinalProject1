using FinalProject1.Models;
using FinalProject1.UsersInterface;

namespace FinalProject1.Services;

internal class SessionService : SessionInterface
{
    private SignIn? CurrentUser = null;
    private AuthService authService;

    /// <summary>
    /// Gets a value indicating whether a user is currently logged in.
    /// </summary>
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
    /// <summary>
    /// Initializes a new instance of the SessionService class.
    /// </summary>
    public SessionService()
    {
        authService = new AuthService();
    }
    /// <summary>
    /// Authenticates a user with the specified username and password.
    /// </summary>
    /// <param name="username">The username used to authenticate.</param>
    /// <param name="password">The password used to authenticate.</param>
    /// <returns><see langword="true"/> if authentication succeeds; otherwise, <see langword="false"/>.</returns>
    public async Task<bool> Login(string username, string password)
    {
        SignIn? user = await authService.GetUserAccount(username, password);
        if (user is not null)
        {
            CurrentUser = user;
            return true;
        }
        return false;
    }
    /// <summary>
    /// Logs out the current user.
    /// </summary>
    /// <returns>A task whose result is <see langword="true"/> when the user is logged out; otherwise, <see langword="false"/>.</returns>
    public Task<bool> LogOut()
    {
        try
        {
            if (IsLoggedIn)
            {
                CurrentUser = null;
                return Task.FromResult(true);
            }
            Console.WriteLine("No User Is Currently Logged In");
            return Task.FromResult(false);
        }
        catch(NullReferenceException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            return Task.FromResult(false);
        }
    }
}