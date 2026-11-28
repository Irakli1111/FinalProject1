namespace FinalProject1.Users;

internal abstract class Client
{
    private static int id = 1;

    public int Id { get; set; } = id++;

    public string? Name { get; set; }

    public string? Password { get; set; }

    protected Client(string name, string password) : base()
    {
        this.Name = name;
        this.Password = password;
        Console.WriteLine($"Id: {Id}, Name: {name}, Password: {password}.");
    }

    public Client()
    {

    }

    public override string ToString()
    {
        return $"You Are Client. Id: {Id}, Name: {Name}, Password: {Password}.";
    }
}