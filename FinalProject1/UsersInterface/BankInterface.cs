using FinalProject1.Models;

namespace FinalProject1.UsersInterface;

internal interface BankInterface
{
    Task AddCard(BankCard card);

    Task<bool> RemoveCard(Guid id);

    Task<BankCard?> GetCardById(Guid id);

    Task<List<BankCard>> GetAllCards();

    Task<bool> Deposit(Guid id, decimal amount);

    Task<bool> Withdraw(Guid id, decimal amount);

    Task<bool> Payment(Guid id, decimal amount);

    Task<bool> LoanRequest(Guid id, decimal amount);

    Task<bool> Transfer(Guid fromCardId, Guid toCardId, decimal amount);
}
