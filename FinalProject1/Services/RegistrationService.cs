using FinalProject1.Models;
using FinalProject1.UsersInterface;

namespace FinalProject1.Services;

internal class RegistrationService : RegistrationInterface
{
    private readonly List<SignUp> users = new List<SignUp>();

    public bool Register(string username, string email, string phoneNumber, int zipCode, int age,
        string password, Genders gender, DateOnly birthDate, string address, Country country)
    {
        if (users.Any(u => u.Username == username))
        {
            Console.WriteLine("Username Already Exists!");
            return false;
        }

        if (users.Any(u => u.Email == email))
        {
            Console.WriteLine("Email Already Exists!");
            return false;
        }

        string passwordHash = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));

        SignUp newUser = new SignUp(username, email, phoneNumber, zipCode, passwordHash, gender, birthDate, address, country);

        if (newUser.Age < 18)
        {
            Console.WriteLine("You Must Be At Least 18 Years Old!");
            return false;
        }

        users.Add(newUser);

        Console.WriteLine("Registration Successful!");
        return true;
    }

    public SignUp? GetUserByUsername(string username)
    {
        return users.FirstOrDefault(u => u.Username == username);
    }

    public List<SignUp> GetAllUsers()
    {
        return users;
    }

    Task<bool> RegistrationInterface.Register(string username, string email, string phoneNumber, int zipCode, int age, string password, Genders gender, DateOnly birthDate, string address, Country country)
    {
        throw new NotImplementedException();
    }

    Task<SignUp?> RegistrationInterface.GetUserByUsername(string username)
    {
        throw new NotImplementedException();
    }

    Task<List<SignUp>> RegistrationInterface.GetAllUsers()
    {
        throw new NotImplementedException();
    }
}
