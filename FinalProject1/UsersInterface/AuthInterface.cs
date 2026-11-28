using FinalProject1.Models;

namespace FinalProject1.UsersInterface;

internal interface AuthInterface
{
    Task<bool> Register(string username, string password);

    Task<bool> DeleteAccount(string username);

    Task<bool> UpdateAccount(string username, string newPassword);

    SignIn? ReadAccountById(int id);

    SignIn? GetUserAccount(string username, string password);

    SignIn? GetUserByUsername(string username);
}
