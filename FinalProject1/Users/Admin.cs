namespace FinalProject1.Users;

internal abstract class Admin : Client
{
    private static int id = 1;

    public int Id1 { get; set; } = id++;

    protected Admin(string name, string password) : base(name, password)
    {
        this.Name = name;
        this.Password = password;
        Console.WriteLine($"Id: {Id1}, Name: {name}, Password: {password}.");
    }

    public Admin()
    {
        
    }

    public override string ToString()
    {
        return $"You Are Admin. Id: {Id1}, Name: {Name}, Password: {Password}.";
    }
}