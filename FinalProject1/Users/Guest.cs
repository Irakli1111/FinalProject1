namespace FinalProject1.Users;

internal abstract class Guest : Client
{
    /// <summary>
    /// Gets or sets the next available identifier.
    /// </summary>
    private static int id = 1;

    /// <summary>
    /// Gets or sets the identifier.
    /// </summary>
    public int Id2 { get; set; } = id++;

    /// <summary>
    /// Initializes a guest with the specified name and password.
    /// </summary>
    /// <param name="name">The guest's name.</param>
    /// <param name="password">The guest's password.</param>
    protected Guest(string name, string password) : base()
    {
        this.Name = name;
        this.Password = password;
        Console.WriteLine($"Id: {Id2}, Name: {name}, Password: {password}.");
    }

    /// <summary>
    /// Initializes a new instance of the Guest class.
    /// </summary>
    public Guest()
    {

    }

    /// <summary>
    /// Returns a string that represents the client and its identifying information.
    /// </summary>
    /// <returns>A string containing the client ID, name, and password.</returns>
    public override string ToString()
    {
        return $"You Are Client. Id: {Id2}, Name: {Name}, Password: {Password}.";
    }
}
