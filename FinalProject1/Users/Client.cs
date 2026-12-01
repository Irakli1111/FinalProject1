using System.Text.Json.Serialization;

namespace FinalProject1.Users;

internal abstract class Client
{
    /// <summary>
    /// Tracks the next available ID.Static variable to keep track of the next available ID
    /// </summary>
    private static int id = 1;

    /// <summary>
    /// Client's unique identifier. Each client will have a unique ID assigned automatically.
    /// </summary>
    public int Id { get; set; } = id++;

    /// <summary>
    /// Gets or sets the name.
    /// </summary>
    [JsonRequired]
    public string? Name { get; set; }

    /// <summary>
    /// Gets or sets the user's password.
    /// </summary>
    /// <remarks><see cref="JsonRequiredAttribute"/> is not required for password documentation.</remarks>
    [JsonRequired]
    public string? Password { get; set; }

    /// <summary>
    /// Initializes a new instance of the Client class with the specified name and password.
    /// </summary>
    /// <param name="name">The name of the client.</param>
    /// <param name="password">The password for the client.</param>
    protected Client(string name, string password) : base()
    {
        this.Name = name;
        this.Password = password;
        Console.WriteLine($"Id: {Id}, Name: {name}, Password: {password}.");
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Client"/> class.
    /// </summary>
    public Client()
    {

    }
    /// <summary>
    /// Returns a string that identifies the client by its ID, name, and password.
    /// </summary>
    /// <returns>A string containing the client ID, name, and password.</returns>
    public override string ToString()
    {
        return $"You Are Client. Id: {Id}, Name: {Name}, Password: {Password}.";
    }
}