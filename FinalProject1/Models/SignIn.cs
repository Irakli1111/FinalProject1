namespace FinalProject1.Models;

internal class SignIn
{
    private static int id = 1;

    public int Id { get; set; } = id++;

    public string? Username { get; set; }

    public string? PasswordHash { get; set; }

    public SignIn(string username, string passwordhash)
    {
        this.Username = username;
        this.PasswordHash = passwordhash;
        Console.WriteLine($"Your Id: {Id}, Your Username: {username}, PasswordHash: {passwordhash}");
    }
    public override string ToString()
    {
        return $"Successfully Signed In! Id: {Id}, Username: {Username}, PasswordHash:{PasswordHash}";
    }
}
