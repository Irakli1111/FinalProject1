using FinalProject1.Models;

namespace FinalProject1.UsersInterface;

internal interface AuthInterface
{
    Task<bool> DeleteAccount(string username);

    Task<bool> UpdateAccount(string username, string newPassword);

    Task<SignIn?> ReadAccountById(int id);

    Task<SignIn?> GetUserAccount(string username, string password);

    Task<SignIn?> GetUserByUsername(string username);
}
