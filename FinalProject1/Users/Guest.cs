namespace FinalProject1.Users;

internal abstract class Guest : Client
{
    private static int id = 1;

    public int Id2 { get; set; } = id++;

    protected Guest(string name, string password) : base()
    {
        this.Name = name;
        this.Password = password;
        Console.WriteLine($"Id: {Id2}, Name: {name}, Password: {password}.");
    }

    public Guest()
    {

    }

    public override string ToString()
    {
        return $"You Are Client. Id: {Id2}, Name: {Name}, Password: {Password}.";
    }
}
