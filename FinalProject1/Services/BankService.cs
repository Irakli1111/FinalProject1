using FinalProject1.Models;
using FinalProject1.UsersInterface;

namespace FinalProject1.Services;

internal class BankService : BankInterface
{
    private readonly List<BankCard> cards = new List<BankCard>();

    public async Task AddCard(BankCard card)
    {
        if (card is null)
            return;

        cards.Add(card);

    public async Task<bool> RemoveCard(Guid id)
    {
        BankCard? card = await GetCardById(id);

        if (card is null)
        {
            Console.WriteLine("Card Not Found!");
            return false;
        }

        cards.Remove(card);
        Console.WriteLine("Card Removed Successfully!");
        return true;
    }

    public Task<BankCard?> GetCardById(Guid id)
    {
        BankCard? card = cards.FirstOrDefault(c => c.Id == id);
        return Task.FromResult(card);
    }

    public Task<List<BankCard>> GetAllCards()
    {
        return Task.FromResult(cards);
    }

    public async Task<bool> Deposit(Guid id, decimal amount)
    {
        BankCard? card = await GetCardById(id);

        if (card is null || amount <= 0)
        {
            Console.WriteLine("Deposit Failed!");
            return false;
        }

        card.Deposit(amount);
        Console.WriteLine("Deposit Successful!");
        return true;
    }

    public async Task<bool> Withdraw(Guid id, decimal amount)
    {
        BankCard? card = await GetCardById(id);

        if (card is null || amount <= 0 || card.Balance < amount)
        {
            Console.WriteLine("Withdrawal Failed!");
            return false;
        }

        card.Withdraw(amount);
        Console.WriteLine("Withdrawal Successful!");
        return true;
    }

    public async Task<bool> Payment(Guid id, decimal amount)
    {
        BankCard? card = await GetCardById(id);

        if (card is null || amount <= 0)
        {
            Console.WriteLine("Payment Failed!");
            return false;
        }

        decimal previousBalance = card.Balance;

            Console.WriteLine("Payment Successful!");
            return true;
        }

    public async Task<bool> LoanRequest(Guid id, decimal amount)
    {
        BankCard? card = await GetCardById(id);

        if (card is null || amount <= 0)
        {
            Console.WriteLine("Loan Request Failed!");
            return false;
        }

        card.LoanRequest(amount);
        Console.WriteLine("Loan Request Successful!");
        return true;
    }
}