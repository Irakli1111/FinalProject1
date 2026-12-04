namespace FinalProject1.Models;

internal class ActivityRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Username { get; set; } = "";

    public string Action { get; set; } = "";

    public DateTime Date { get; set; } = DateTime.Now;
}
