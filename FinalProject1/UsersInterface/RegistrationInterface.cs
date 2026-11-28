using FinalProject1.Models;

namespace FinalProject1.UsersInterface;

internal interface RegistrationInterface
{
    Task<bool> Register(string username, string email, string phoneNumber, int zipCode, int age,
        string password, Genders gender, DateOnly birthDate, string address, Country country);

    Task<SignUp?> GetUserByUsername(string username);

    Task<List<SignUp>> GetAllUsers();
}
