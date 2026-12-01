using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace FinalProject1.Models;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "CardType")]
[JsonDerivedType(typeof(DebitCard), "DebitCard")]
[JsonDerivedType(typeof(PlusCard), "PlusCard")]
[JsonDerivedType(typeof(CreditCard), "CreditCard")]
internal abstract class BankCard
{
    /// <summary>
    /// Synchronizes access to balance operations.
    /// </summary>
    private readonly Lock balancelock = new Lock();

    /// <summary>
    /// Gets or initializes the unique identifier.
    /// </summary>
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>
    /// Gets or initializes the personal identification number.
    /// </summary>
    /// <remarks>The PIN must contain exactly four digits.</remarks>
    [JsonRequired]
    [RegularExpression(@"^\d{4}$", ErrorMessage = "PIN must contain exactly 4 digits.")]
    public string? PIN { get; init; }

    /// <summary>
    /// Gets or initializes the card number.
    /// </summary>
    /// <remarks>The card number must contain exactly 16 digits.</remarks>
    [JsonRequired]
    [RegularExpression(@"^\d{16}$", ErrorMessage = "Card Number must contain exactly 16 digits.")]
    public string? CardNumber { get; init; }

    /// <summary>
    /// Gets or sets the date on which the bank card expires.
    /// </summary>
    [JsonRequired]
    public DateOnly ExpirationDate { get; set; }

    /// <summary>
    /// Gets or initializes the name of the cardholder.
    /// </summary>
    /// <remarks>Must contain 2 to 50 characters.</remarks>
    [JsonRequired]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Holder Name Must Be Between 2 And 50 Characters Long.")]
    public string? HolderName { get; init; }

    /// <summary>
    /// Gets or sets the account balance.
    /// </summary>
    [JsonRequired]
    public decimal Balance { get; set; }

    /// <summary>
    /// Initializes a new bank card with the specified credentials and balance.
    /// </summary>
    /// <param name="pin">The personal identification number assigned to the card.</param>
    /// <param name="cardnumber">The card number.</param>
    /// <param name="expirationdate">The date on which the card expires.</param>
    /// <param name="holdername">The name of the cardholder.</param>
    /// <param name="balance">The initial balance available on the card.</param>
    public BankCard(string pin, string cardnumber, DateOnly expirationdate, string holdername, decimal balance)
    {
        this.PIN = pin;
        this.CardNumber = cardnumber;
        this.ExpirationDate = expirationdate;
        this.HolderName = holdername;
        this.Balance = balance;
    }
    /// <summary>
    /// Processes a payment for the specified amount.
    /// </summary>
    /// <param name="amount">The payment amount.</param>
    /// <returns><see langword="true"/> when the payment succeeds; otherwise, <see langword="false"/>.</returns>
    public abstract bool Payment(decimal amount);

    /// <summary>
    /// Writes the bank card details to the standard output.
    /// </summary>
    public virtual void Print()
    {
        Console.WriteLine($"Id: {Id}, Holder Name: {HolderName}, Balance: {Balance}, PIN: {PIN}, Card Number: {CardNumber}, Expiration Date: {ExpirationDate}");
    }

    /// <summary>
    /// Adds a positive amount to the account balance.
    /// </summary>
    /// <param name="amount">The amount to deposit.</param>
    /// <returns><see langword="true"/> when the deposit succeeds; otherwise, <see langword="false"/>.</returns>
    public virtual bool Deposit(decimal amount)
    {
        lock (balancelock)
        {
            if (amount <= 0)
            {
                return false;
            }
            Balance += amount;
            Console.WriteLine($"Balance: {Balance}, Deposit Successful!");
            return true;
        }
    }

    /// <summary>
    /// Withdraws funds from the account.
    /// </summary>
    /// <remarks>Returns false when the amount is less than or equal to zero or exceeds the available
    /// balance.</remarks>
    /// <param name="amount">The amount to withdraw.</param>
    /// <returns><see langword="true"/> when the withdrawal succeeds; otherwise, <see langword="false"/>.</returns>
    public virtual bool Withdraw(decimal amount)
    {
        lock (balancelock)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Invalid Withdrawal Amount!");
                return false;
            }
            if (Balance < amount)
            {
                Console.WriteLine($"Balance: {Balance}, Not Enough Money!");
                return false;
            }
            this.Balance -= amount;
            Console.WriteLine($"Balance: {Balance}, Withdraw Successful!");
            return true;
        }
    }

    /// <summary>
    /// Attempts to add a loan amount to the account balance.
    /// </summary>
    /// <param name="amount">The positive amount to add to the account balance.</param>
    /// <returns><see langword="true"/> if the loan request succeeds; otherwise, <see langword="false"/>.</returns>
    public virtual bool LoanRequest(decimal amount)
    {
        lock (balancelock)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Loan Request Failed!");
                return false;
            }
            Balance += amount;
            Console.WriteLine("Loan Request Successful!");
            Console.WriteLine($"Loan Amount: {amount}");
            Console.WriteLine($"Balance: {Balance}");
            return true;
        }
    }
}