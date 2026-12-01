namespace FinalProject1.Users;

internal abstract class Admin : Client
{
    /// <summary>
    /// provides a unique identifier for each instance of the Admin class.
    /// </summary>
    private static int id = 1;

    /// <summary>
    /// Gets or sets the unique identifier for the instance.
    /// </summary>
    public int Id1 { get; set; } = id++;

    /// <summary>
    /// Initializes a new instance of the Admin class with the specified name and password.Initializes a new instance of the Admin class with the specified name and password.The administrator's name.The password for the administrator.
    /// </summary>
    /// <param name="name">The administrator's name.</param>
    /// <param name="password">The password for the administrator.</param>
    protected Admin(string name, string password) : base(name, password)
    {
        this.Name = name;
        this.Password = password;
        Console.WriteLine($"Id: {Id1}, Name: {name}, Password: {password}.");
    }

    /// <summary>
    /// Initializes a new instance of the Admin class.
    /// </summary>
    public Admin()
    {
        
    }

    /// <summary>
    /// Gets a string representation of the instance.
    /// </summary>
    /// <returns>A string that represents the current object.</returns>
    public override string ToString()
    {
        return $"You Are Admin. Id: {Id1}, Name: {Name}, Password: {Password}.";
    }
}