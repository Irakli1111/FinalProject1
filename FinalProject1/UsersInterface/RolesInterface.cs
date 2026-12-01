using FinalProject1.Users;
namespace FinalProject1.UsersInterface;

internal interface RolesInterface
{
    UserRole GetRole(string username);

    Task<bool> SetRole(string username, UserRole newRole);

    Task<bool> AddRole(string username);

    bool IsAdmin(string username);

    bool IsClient(string username);

    bool IsGuest(string username);
}
