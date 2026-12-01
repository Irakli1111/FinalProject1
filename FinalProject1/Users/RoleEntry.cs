using System.Text.Json.Serialization;

namespace FinalProject1.Users;

internal class RoleEntry
{
    /// <summary>
    /// Gets or sets the username.
    /// </summary>
    public string Username { get; set; } = "";

    /// <summary>
    /// Gets or sets the role assigned to the user.
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public UserRole Role { get; set; } = UserRole.Client;
}
