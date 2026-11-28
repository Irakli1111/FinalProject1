using FinalProject1.Models;
using FinalProject1.UsersInterface;

namespace FinalProject1.Services;

internal class BankService : BankInterface
{
    private readonly List<BankCard> cards = new List<BankCard>();

    public void AddCard(BankCard card)
    {
        if (card is null)
        {
            Console.WriteLine("Invalid Card!");
            return;
        }

        cards.Add(card);
        Console.WriteLine("Card Added Successfully!");
    }

    public bool RemoveCard(Guid id)
    {
        BankCard? card = GetCardById(id);

        if (card is null)
        {
            Console.WriteLine("Card Not Found!");
            return false;
        }

        cards.Remove(card);
        Console.WriteLine("Card Removed Successfully!");
        return true;
    }

    public BankCard? GetCardById(Guid id)
    {
        return cards.FirstOrDefault(c => c.Id == id);
    }

    public List<BankCard> GetAllCards()
    {
        return cards;
    }

    public bool Deposit(Guid id, decimal amount)
    {
        BankCard? card = GetCardById(id);

        if (card is null || amount <= 0)
        {
            Console.WriteLine("Deposit Failed!");
            return false;
        }

        card.Deposit(amount);
        Console.WriteLine("Deposit Successful!");
        return true;
    }

    public bool Withdraw(Guid id, decimal amount)
    {
        BankCard? card = GetCardById(id);

        if (card is null || amount <= 0 || card.Balance < amount)
        {
            Console.WriteLine("Withdrawal Failed!");
            return false;
        }

        card.Withdraw(amount);
        Console.WriteLine("Withdrawal Successful!");
        return true;
    }

    public bool Payment(Guid id, decimal amount)
    {
        BankCard? card = GetCardById(id);

        if (card is null || amount <= 0)
        {
            Console.WriteLine("Payment Failed!");
            return false;
        }

        decimal previousBalance = card.Balance;

        card.Payment(amount);

        if (card.Balance < previousBalance)
        {
            Console.WriteLine("Payment Successful!");
            return true;
        }

        return false;
    }

    public bool LoanRequest(Guid id, decimal amount)
    {
        BankCard? card = GetCardById(id);

        if (card is null || amount <= 0)
        {
            Console.WriteLine("Loan Request Failed!");
            return false;
        }

        card.LoanRequest(amount);
        Console.WriteLine("Loan Request Successful!");
        return true;
    }

    Task BankInterface.AddCard(BankCard card)
    {
        throw new NotImplementedException();
    }

    Task<bool> BankInterface.RemoveCard(Guid id)
    {
        throw new NotImplementedException();
    }

    Task<BankCard?> BankInterface.GetCardById(Guid id)
    {
        throw new NotImplementedException();
    }

    Task<List<BankCard>> BankInterface.GetAllCards()
    {
        throw new NotImplementedException();
    }

    Task<bool> BankInterface.Deposit(Guid id, decimal amount)
    {
        throw new NotImplementedException();
    }

    Task<bool> BankInterface.Withdraw(Guid id, decimal amount)
    {
        throw new NotImplementedException();
    }

    Task<bool> BankInterface.Payment(Guid id, decimal amount)
    {
        throw new NotImplementedException();
    }

    Task<bool> BankInterface.LoanRequest(Guid id, decimal amount)
    {
        throw new NotImplementedException();
    }
}