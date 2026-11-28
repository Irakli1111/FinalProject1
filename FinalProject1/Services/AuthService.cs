using FinalProject1.Models;
using FinalProject1.UsersInterface;

namespace FinalProject1.Services;

internal class AuthService : AuthInterface
{
    private readonly FileService<SignIn> fileService = new FileService<SignIn>("users.json");

    public List<SignIn> users = new List<SignIn>();

    public AuthService()
    {
        users = fileService.Load();
    }

    public async Task<bool> Register(string username, string password)
    {
        try
        {
            SignIn? existingUser = users.FirstOrDefault(u => u.Username == username);

            if (existingUser is not null)
            {
                Console.WriteLine("Username Is Already Used!");
                return false;
            }

            SignIn newUser = new SignIn(username, GetHashPassword(password));

            users.Add(newUser);

            await fileService.SaveAsync(users);

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> DeleteAccount(string username)
    {
        SignIn? user = users.FirstOrDefault(u => u.Username == username);

        if (user is null)
        {
            return false;
        }

        users.Remove(user);
        await fileService.SaveAsync(users);
        return true;
    }

    public async Task<bool> UpdateAccount(
        string username, string newPassword)
    {
        SignIn? existingUser = users.FirstOrDefault(u => u.Username == username);

        if (existingUser is null)
        {
            return false;
        }

        existingUser.PasswordHash = GetHashPassword(newPassword);
        await fileService.SaveAsync(users);
        return true;
    }

    public SignIn? ReadAccountById(int id)
    {
        return users.FirstOrDefault(u => u.Id == id);
    }

    public SignIn? GetUserAccount(string username, string password)
    {
        return users.FirstOrDefault(u => u.Username == username && u.PasswordHash == GetHashPassword(password));
    }

    public SignIn? GetUserByUsername(string username)
    {
        return users.FirstOrDefault(u => u.Username == username);
    }

    private string GetHashPassword(string password)
    {
        return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
    }
}
