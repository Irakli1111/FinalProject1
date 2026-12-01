using FinalProject1.Users;

namespace FinalProject1.Services;

internal class RolesService
{
    /// <summary>
    /// Provides file-based access to role entries stored in Roles.json.
    /// </summary>
    private readonly FileService<RoleEntry> fileService = new FileService<RoleEntry>("Roles.json");

    /// <summary>
    /// Contains the available role entries.
    /// </summary>
    private List<RoleEntry> roles = new();

    /// <summary>
    /// Initializes a new instance of the RolesService class.
    /// </summary>
    /// <remarks>Loads the available roles from the file service.</remarks>
    public RolesService()
    {
        roles = fileService.Load();
    }
    /// <summary>
    /// Adds a client role for the specified username.
    /// </summary>
    /// <remarks>Usernames are compared using ordinal ignore-case matching.</remarks>
    /// <param name="username">The username to assign the client role to.</param>
    /// <returns><see langword="true"/> if the role was added; otherwise, <see langword="false"/> if the username already has a
    /// role.</returns>
    public async Task<bool> AddRole(string username)
    {
        if (roles.Any(u =>
            u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
        {
            return false;
        }

        RoleEntry newRole = new RoleEntry
        {
            Username = username,
            Role = UserRole.Client
        };

        roles.Add(newRole);

        await fileService.SaveAsync(roles);

        return true;
    }
    /// <summary>
    /// Changes the role assigned to a user.
    /// </summary>
    /// <remarks>The username match is case-insensitive.</remarks>
    /// <param name="username">The username of the user whose role will be changed.</param>
    /// <param name="newRole">The role to assign to the user.</param>
    /// <returns><see langword="true"/> when the user's role is updated and saved; otherwise, <see langword="false"/>.</returns>
    public async Task<bool> SetRole(string username, UserRole newRole)
    {
        RoleEntry? user = roles.FirstOrDefault(
            u => u.Username.Equals(
                username,
                StringComparison.OrdinalIgnoreCase));

        if (user is null)
        {
            return false;
        }

        user.Role = newRole;

        await fileService.SaveAsync(roles);

        return true;
    }
    /// <summary>
    /// Synchronizes the role entries with the specified usernames.
    /// </summary>
    /// <remarks>Only new usernames are added. The role data is saved asynchronously when a username is
    /// added.</remarks>
    /// <param name="usernames">The usernames to add as client role entries if they do not already exist.</param>
    /// <returns>A task that represents the asynchronous synchronization operation.</returns>
    public async Task SyncUsers(IEnumerable<string> usernames)
    {
        bool changed = false;

        foreach (string username in usernames)
        {
            if (!roles.Any(u =>
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
            {
                roles.Add(new RoleEntry
                {
                    Username = username,
                    Role = UserRole.Client
                });

                changed = true;
            }
        }

        if (changed)
        {
            await fileService.SaveAsync(roles);
        }
    }
    /// <summary>
    /// Gets the role assigned to the specified username.
    /// </summary>
    /// <remarks>The username comparison is case-insensitive.</remarks>
    /// <param name="username">The username to find.</param>
    /// <returns>The assigned <see cref="UserRole"/>; <see cref="UserRole.Client"/> when no role is assigned.</returns>
    public UserRole GetRole(string username)
    {
        RoleEntry? user = roles.FirstOrDefault(
            u => u.Username.Equals(
                username,
                StringComparison.OrdinalIgnoreCase));

        return user?.Role ?? UserRole.Client;
    }
    /// <summary>
    /// Determines whether the specified user has the administrator role.
    /// </summary>
    /// <param name="username">The username of the user to check.</param>
    /// <returns><see langword="true"/> if the user has the administrator role; otherwise, <see langword="false"/>.</returns>
    public bool IsAdmin(string username)
    {
        return GetRole(username) == UserRole.Admin;
    }
    /// <summary>
    /// Determines whether the specified user has the client role.
    /// </summary>
    /// <param name="username">The username of the user to check.</param>
    /// <returns><see langword="true"/> if the user has the client role; otherwise, <see langword="false"/>.</returns>
    public bool IsClient(string username)
    {
        return GetRole(username) == UserRole.Client;
    }
    /// <summary>
    /// Determines whether the specified user is assigned the guest role.
    /// </summary>
    /// <param name="username">The username to evaluate.</param>
    /// <returns><see langword="true"/> if the user has the guest role; otherwise, <see langword="false"/>.</returns>
    public bool IsGuest(string username)
    {
        return GetRole(username) == UserRole.Guest;
    }
}