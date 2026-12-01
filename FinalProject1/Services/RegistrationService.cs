using FinalProject1.Models;
using FinalProject1.UsersInterface;

namespace FinalProject1.Services;

internal class RegistrationService : RegistrationInterface
{
    /// <summary>
    /// Stores the registered users.
    /// </summary>
    private readonly List<SignUp> users = new List<SignUp>();

    /// <summary>
    /// Provides file-based storage for sign-up registrations.
    /// </summary>
    private readonly FileService<SignUp> fileService = new FileService<SignUp>("Registrations.json");

    /// <summary>
    /// Registers a new user when the username and email are unique and the user meets the age requirement.
    /// </summary>
    /// <param name="username">The username to register.</param>
    /// <param name="email">The email address to register.</param>
    /// <param name="phoneNumber">The user's phone number.</param>
    /// <param name="zipCode">The user's postal code.</param>
    /// <param name="age">The user's age.</param>
    /// <param name="password">The user's password.</param>
    /// <param name="gender">The user's gender.</param>
    /// <param name="birthDate">The user's birth date.</param>
    /// <param name="address">The user's address.</param>
    /// <param name="country">The user's country.</param>
    /// <returns><see langword="true"/> if the user is registered successfully; otherwise, <see langword="false"/>.</returns>
    public async Task<bool> Register(string username, string email, string phoneNumber, int zipCode, int age,
        string password, Genders gender, DateOnly birthDate, string address, Country country)
    {
        if (users.Any(u => u.Username == username))
        {
            Console.WriteLine("Username Already Exists!");
            return await Task.FromResult(false);
        }

        if (users.Any(u => u.Email == email))
        {
            Console.WriteLine("Email Already Exists!");
            return await Task.FromResult(false);
        }

        string passwordHash = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));

        SignUp newUser = new SignUp(username, email, phoneNumber, zipCode, passwordHash, gender, birthDate, address, country);

        if (newUser.Age < 18)
        {
            Console.WriteLine("You Must Be At Least 18 Years Old!");
            return await Task.FromResult(false);
        }

        users.Add(newUser);

        await fileService.SaveAsync(users);

        return true;
    }
    /// <summary>
    /// Gets a user by username.
    /// </summary>
    /// <param name="username">The username to search for.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the matching user, or <see
    /// langword="null"/> if no user is found.</returns>
    public Task<SignUp?> GetUserByUsername(string username)
    {
        SignUp? user = users.FirstOrDefault(u => u.Username == username);

        return Task.FromResult(user);
    }
    /// <summary>
    /// Retrieves all registered users.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result contains all registered users.</returns>
    public Task<List<SignUp>> GetAllUsers()
    {
        return Task.FromResult(users);
    }
}
