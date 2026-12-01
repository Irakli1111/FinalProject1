namespace FinalProject1.Models;

internal class DebitCard : BankCard
{
    /// <summary>
    /// Initializes a new debit card.
    /// </summary>
    /// <param name="pin">The personal identification number for the card.</param>
    /// <param name="cardnumber">The card number.</param>
    /// <param name="expirationdate">The card expiration date.</param>
    /// <param name="holdername">The name of the cardholder.</param>
    /// <param name="balance">The initial card balance.</param>
    public DebitCard(string pin, string cardnumber, DateOnly expirationdate, string holdername, decimal balance) 
        : base(pin, cardnumber, expirationdate, holdername, balance)
    {
    }

    /// <summary>
    /// Attempts to process a payment against the available balance.
    /// </summary>
    /// <remarks>The payment succeeds only when the amount is greater than zero and does not exceed the
    /// balance.</remarks>
    /// <param name="amount">The positive payment amount.</param>
    /// <returns><see langword="true"/> if the payment succeeds and reduces the balance; otherwise, <see langword="false"/>.</returns>
    public override bool Payment(decimal amount)
    {
        if (amount > 0 && Balance >= amount)
        {
            Balance -= amount;
            return true;
        }
        else
        {
            Console.WriteLine("Payment Failed");
        }
        return false;
    }
}
internal class PlusCard : DebitCard
{
    /// <summary>
    /// Initializes a new instance of the PlusCard class.
    /// </summary>
    /// <param name="pin">The personal identification number for the card.</param>
    /// <param name="cardnumber">The card number.</param>
    /// <param name="expirationdate">The date when the card expires.</param>
    /// <param name="holdername">The name of the cardholder.</param>
    /// <param name="balance">The initial card balance.</param>
    public PlusCard(string pin, string cardnumber, DateOnly expirationdate, string holdername, decimal balance) 
        : base(pin, cardnumber, expirationdate, holdername, balance)
    {
    }

    /// <summary>
    /// Gets or sets the number of plus points.
    /// </summary>
    public decimal PlusPoints { get; set; }

    /// <summary>
    /// Processes a payment and awards plus points when the payment succeeds.
    /// </summary>
    /// <param name="amount">The payment amount.</param>
    /// <returns>true if the payment succeeds; otherwise, false.</returns>
    public override bool Payment(decimal amount)
    {
        bool success = base.Payment(amount);

        if (success)
        {
            PlusPoints += amount;

            Console.WriteLine($"You Have Earned {amount} Plus Points, Now You Have {PlusPoints} Plus Points.");
        }

        return success;
    }
}
internal class CreditCard : BankCard
{
    /// <summary>
    /// Gets or sets the maximum amount of credit available.
    /// </summary>
    public decimal CreditLimit { get; set; }
    /// <summary>
    /// Initializes a new credit card with its PIN, card number, expiration date, holder name, balance, and credit
    /// limit.
    /// </summary>
    /// <param name="pin">The personal identification number for the card.</param>
    /// <param name="cardnumber">The card number.</param>
    /// <param name="expirationdate">The date on which the card expires.</param>
    /// <param name="holdername">The name of the card holder.</param>
    /// <param name="balance">The initial account balance.</param>
    /// <param name="creditlimit">The maximum credit available on the card.</param>
    public CreditCard(string pin, string cardnumber, DateOnly expirationdate, string holdername, decimal balance, decimal creditlimit) 
        : base(pin, cardnumber, expirationdate, holdername, balance)
    {
        this.CreditLimit = creditlimit;
    }

    /// <summary>
    /// Processes a payment against the account balance.
    /// </summary>
    /// <remarks>The payment fails when the account balance is zero or less and the payment exceeds the
    /// available credit limit.</remarks>
    /// <param name="amount">The payment amount.</param>
    /// <returns><see langword="true"/> if the payment succeeds; otherwise, <see langword="false"/>.</returns>
    public override bool Payment(decimal amount)
    {
        if(Balance <= 0 && CreditLimit < amount)
        {
            Console.WriteLine("You Run Out Of The Credit Limit");
            return false;
        }
        else
        {
            Balance -= amount;
        }
        return true;
    }
    /// <summary>
    /// Prints the base card information and credit limit.
    /// </summary>
    public override void Print()
    {
        base.Print();
        Console.WriteLine($"Credit Limit: {CreditLimit}");
    }
}