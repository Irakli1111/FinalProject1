using FinalProject1.Models;
using FinalProject1.UsersInterface;

namespace FinalProject1.Services;

internal class BankService : BankInterface
{
    /// <summary>
    /// Stores the bank cards managed by the service.
    /// </summary>
    private readonly List<BankCard> cards;

    /// <summary>
    /// Provides file operations for bank card records.
    /// </summary>
    private readonly FileService<BankCard> fileService;

    /// <summary>
    /// Initializes a new instance of the BankService class and loads bank cards from storage.
    /// </summary>
    public BankService()
    {
        fileService = new FileService<BankCard>("Cards.json");
        cards = fileService.Load();
    }
    /// <summary>
    /// Adds a bank card and saves the updated card collection.
    /// </summary>
    /// <remarks>No card is added when <paramref name="card"/> is <see langword="null"/>.</remarks>
    /// <param name="card">The bank card to add.</param>
    /// <returns>A task that represents the asynchronous add operation.</returns>
    public async Task AddCard(BankCard card)
    {
        if (card is null)
            return;

        Console.WriteLine($"Actual type: {card.GetType().Name}");

        cards.Add(card);

        await fileService.SaveAsync(cards);
    }
    /// <summary>
    /// Removes the bank card with the specified identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the bank card to remove.</param>
    /// <returns><see langword="true"/> when the card is removed; otherwise, <see langword="false"/>.</returns>
    public async Task<bool> RemoveCard(Guid id)
    {
        BankCard? card = await GetCardById(id);

        if (card is null)
        {
            Console.WriteLine("Card Not Found!");
            return false;
        }

        cards.Remove(card);
        await fileService.SaveAsync(cards);

        Console.WriteLine("Card Removed Successfully!");
        return true;
    }
    /// <summary>
    /// Gets a bank card by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the bank card.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the matching bank card, or <see
    /// langword="null"/> if no bank card has the specified identifier.</returns>
    public Task<BankCard?> GetCardById(Guid id)
    {
        BankCard? card = cards.FirstOrDefault(c => c.Id == id);
        return Task.FromResult(card);
    }
    /// <summary>
    /// Gets all bank cards.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result contains the list of bank cards.</returns>
    public Task<List<BankCard>> GetAllCards()
    {
        return Task.FromResult(cards);
    }
    /// <summary>
    /// Deposits the specified amount into the bank card with the given identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the bank card.</param>
    /// <param name="amount">The amount to deposit.</param>
    /// <returns>A task that represents the asynchronous operation. The task result 
    /// contains a value indicating whether the deposit was successful.</returns>
    public async Task<bool> Deposit(Guid id, decimal amount)
    {
        BankCard? card = await GetCardById(id);

        if (card is null || !card.Deposit(amount))
        {
            Console.WriteLine("Deposit Failed!");
            return false;
        }

        await fileService.SaveAsync(cards);

        Console.WriteLine("Deposit Successful!");
        return true;
    }
    /// <summary>
    /// Withdraws an amount from a bank card.
    /// </summary>
    /// <remarks>The withdrawal fails if the card does not exist or the amount is invalid.</remarks>
    /// <param name="id">The unique identifier of the bank card.</param>
    /// <param name="amount">The amount to withdraw.</param>
    /// <returns><see langword="true"/> when the withdrawal succeeds; otherwise, <see langword="false"/>.</returns>
    public async Task<bool> Withdraw(Guid id, decimal amount)
    {
        BankCard? card = await GetCardById(id);

        if (card is null || !card.Withdraw(amount))
        {
            Console.WriteLine("Withdrawal Failed!");
            return false;
        }

        await fileService.SaveAsync(cards);

        Console.WriteLine("Withdrawal Successful!");
        return true;
    }
    /// <summary>
    /// Processes a payment for the bank card identified by the specified ID.
    /// </summary>
    /// <param name="id">The unique identifier of the bank card.</param>
    /// <param name="amount">The amount to charge.</param>
    /// <returns><see langword="true"/> when the payment succeeds; otherwise, <see langword="false"/>.</returns>
    public async Task<bool> Payment(Guid id, decimal amount)
    {
        BankCard? card = await GetCardById(id);

        if (card is null || !card.Payment(amount))
        {
            Console.WriteLine("Payment Failed!");
            return false;
        }

        await fileService.SaveAsync(cards);

        Console.WriteLine("Payment Successful!");
        return true;
    }
    /// <summary>
    /// Requests a loan against a bank card.
    /// </summary>
    /// <param name="id">The identifier of the bank card.</param>
    /// <param name="amount">The loan amount to request.</param>
    /// <returns><see langword="true"/> when the loan request succeeds; otherwise, <see langword="false"/>.</returns>
    public async Task<bool> LoanRequest(Guid id, decimal amount)
    {
        BankCard? card = await GetCardById(id);

        if (card is null || !card.LoanRequest(amount))
        {
            Console.WriteLine("Loan Request Failed!");
            return false;
        }

        await fileService.SaveAsync(cards);

        Console.WriteLine("Loan Request Successful!");
        return true;
    }

    /// <summary>
    /// Transfers an amount from one bank card to another.
    /// </summary>
    /// <param name="fromCardId">The identifier of the bank card to withdraw from.</param>
    /// <param name="toCardId">The identifier of the bank card to deposit into.</param>
    /// <param name="amount">The amount to transfer.</param>
    /// <returns><see langword="true"/> when the transfer succeeds; otherwise, <see langword="false"/>.</returns>
    public async Task<bool> Transfer(Guid fromCardId, Guid toCardId, decimal amount)
    {

        if (amount <= 0)
        {
            Console.WriteLine("Invalid Transfer Amount!");
            return false;
        }

        if (fromCardId == toCardId)
        {
            Console.WriteLine("Cannot Transfer To The Same Card!");
            return false;
        }

        lock (cards)
        {
            BankCard? fromCard = cards.FirstOrDefault(c => c.Id == fromCardId);
            BankCard? toCard = cards.FirstOrDefault(c => c.Id == toCardId);

            if (fromCard is null || toCard is null)
            {
                Console.WriteLine("One Or Both Cards Not Found!");
                return false;
            }

            if (fromCard.Balance < amount)
            {
                Console.WriteLine("Insufficient Funds!");
                return false;
            }

            if (!fromCard.Withdraw(amount))
            {
                return false;
            }

            toCard.Deposit(amount);
        }

        await fileService.SaveAsync(cards);

        Console.WriteLine("Transfer Successful!");

        return true;
    }
}