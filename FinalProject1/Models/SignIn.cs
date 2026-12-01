using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace FinalProject1.Models;

internal class SignIn
{
    /// <summary>
    /// Stores the current identifier value.
    /// </summary>
    private static int id = 1;

    /// <summary>
    /// Gets or sets the identifier.
    /// </summary>
    public int Id { get; set; } = id++;

    /// <summary>
    /// Gets or sets the username.
    /// </summary>
    /// <remarks>A value is required.</remarks>
    [JsonRequired]
    [Required(ErrorMessage = "Username Is Required!")]
    public string? Username { get; set; }

    /// <summary>
    /// Gets or sets the hashed password.
    /// </summary>
    /// <remarks>A password is required.</remarks>
    [JsonRequired]
    [Required(ErrorMessage = "Password Is Required!")]
    public string? PasswordHash { get; set; }

    /// <summary>
    /// Initializes a sign-in with a username and password hash.
    /// </summary>
    /// <param name="username">The username associated with the sign-in.</param>
    /// <param name="passwordhash">The hashed password associated with the sign-in.</param>
    public SignIn(string username, string passwordhash)
    {
        this.Username = username;
        this.PasswordHash = passwordhash;
        Console.WriteLine($"Your Id: {Id}, Your Username: {username}, PasswordHash: {passwordhash}");
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SignIn"/> class.
    /// </summary>
    public SignIn()
    {
    }

    /// <summary>
    /// Returns a string that describes the successfully signed-in user.
    /// </summary>
    /// <returns>A formatted string containing the user ID, username, and password hash.</returns>
    public override string ToString()
    {
        return $"Successfully Signed In! Id: {Id}, Username: {Username}, PasswordHash:{PasswordHash}";
    }
}
