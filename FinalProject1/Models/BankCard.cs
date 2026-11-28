namespace FinalProject1.Models;

internal abstract class BankCard
{
    public Guid Id { get; init; }

    public string? PIN { get; init; }

    public string? CardNumber { get; init; }

    public DateOnly ExpirationDate { get; set; }

    public string? HolderName { get; init; }

    public decimal Balance { get; set; }

    public BankCard()
    {
        this.Id = Guid.NewGuid();
    }
    public BankCard(string pin, string cardnumber, DateOnly expirationdate, string holdername, decimal balance)
    {
        this.PIN = pin;
        this.CardNumber = cardnumber;
        this.ExpirationDate = expirationdate;
        this.HolderName = holdername;
        this.Balance = balance;
    }
    public abstract bool Payment(decimal amount);

    public virtual void Print()
    {
        Console.WriteLine($"Id: {Id}, Holder Name: {HolderName}, Balance: {Balance}, PIN: {PIN}, Card Number: {CardNumber}, Expiration Date: {ExpirationDate}");
    }

    public virtual bool Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            return false;
        }
        Balance += amount;
        return true;
    }
    public virtual bool Withdraw(decimal amount)
    {
        if (amount > 0 && Balance >= amount)
        {
            this.Balance -= amount;
            return true;
        }
        else
        {
            Console.WriteLine("Payment Failed!");
        }
        return false;
    }
    public virtual bool LoanRequest(decimal amount)
    {
        if (amount > 0)
        {
            this.Balance += amount;
            return true;
        }
        else
        {
            Console.WriteLine("Loan Request Failed!");
        }
        return false;
    }
}