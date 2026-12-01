using FinalProject1.Models;
using FinalProject1.UsersInterface;

namespace FinalProject1.Services;

internal class AuthService : AuthInterface
{
    /// <summary>
    /// Provides file-based storage for sign-in records in Users.json.
    /// </summary>
    private readonly FileService<SignIn> fileService = new FileService<SignIn>("Users.json");

    /// <summary>
    /// The collection of user sign-in records.
    /// </summary>
    public List<SignIn> users = new List<SignIn>();

    /// <summary>
    /// Initializes a new instance of the AuthService class.
    /// </summary>
    /// <remarks>Loads the persisted users through the file service.</remarks>
    public AuthService()
    {
        users = fileService.Load();
    }
    /// <summary>
    /// Registers a new user with the specified credentials.
    /// </summary>
    /// <remarks>The username must be unique.</remarks>
    /// <param name="username">The username for the new user.</param>
    /// <param name="password">The password for the new user.</param>
    /// <returns>A task that represents the asynchronous registration operation. The task result is <see langword="true"/> when
    /// the user is registered; otherwise, <see langword="false"/>.</returns>
    public async Task<bool> Register(string username,string password)
    {
        try
        {
            if (users.Any(u => u.Username == username))
            {
                Console.WriteLine("Username Already Exists!");
                return false;
            }


            SignIn newUser = new SignIn()
            {
                Id = users.Count == 0 ? 1 : users.Max(u => u.Id) + 1,Username = username,PasswordHash = GetHashPassword(password)
            };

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

    /// <summary>
    /// Deletes the account associated with the specified username.
    /// </summary>
    /// <param name="username">The username of the account to delete.</param>
    /// <returns>True if the account was deleted and saved; otherwise, false.</returns>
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
    /// <summary>
    /// Updates the password for an existing account.
    /// </summary>
    /// <param name="username">The username identifying the account to update.</param>
    /// <param name="newPassword">The new password for the account.</param>
    /// <returns><see langword="true"/> if the account was updated; otherwise, <see langword="false"/>.</returns>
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
    /// <summary>
    /// Reads an account by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the account.</param>
    /// <returns>A task containing the matching account, or <see langword="null"/> if no account has the specified identifier.</returns>
    public Task<SignIn?> ReadAccountById(int id)
    {
        SignIn? user = users.FirstOrDefault(u => u.Id == id);


        return Task.FromResult(user);
    }
    /// <summary>
    /// Retrieves a user account that matches the specified username and password.
    /// </summary>
    /// <param name="username">The username of the account.</param>
    /// <param name="password">The password associated with the account.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the matching sign-in account, or
    /// null if no account matches.</returns>
    public Task<SignIn?> GetUserAccount(string username, string password)
    {
        string passwordHash = GetHashPassword(password);

        SignIn? user = users.FirstOrDefault(u => u.Username == username && u.PasswordHash == GetHashPassword(password));

        return Task.FromResult(user);
    }
    /// <summary>
    /// Gets the user associated with the specified username.
    /// </summary>
    /// <param name="username">The username of the user to find.</param>
    /// <returns>A task containing the matching sign-in information, or <see langword="null"/> when no matching user exists.</returns>
    public Task<SignIn?> GetUserByUsername(string username)
    {
        SignIn? user = users.FirstOrDefault(u => u.Username == username);

        return Task.FromResult(user);
    }
    /// <summary>
    /// Encodes a password using UTF-8 and Base64.
    /// </summary>
    /// <remarks>This method performs encoding, not cryptographic hashing. It is not suitable for securely
    /// storing passwords.</remarks>
    /// <param name="password">The password to encode.</param>
    /// <returns>The Base64-encoded UTF-8 representation of the password.</returns>
    private string GetHashPassword(string password)
    {
        return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
    }
}
