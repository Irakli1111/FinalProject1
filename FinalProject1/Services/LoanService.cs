using FinalProject1.Models;

namespace FinalProject1.Services;

internal class LoanService
{
    public List<Loan> Loans { get; private set; } = new();

    public Loan CreateLoan(string username, Guid cardId, decimal amount, int years, decimal monthlyIncome)
    {
        Loan loan = new Loan
        {
            Username = username,
            CardId = cardId,
            Amount = amount,
            Years = years,
            MonthlyIncome = monthlyIncome,
            Status = LoanStatus.Pending
        };

        loan.CalculateLoan();

        Loans.Add(loan);

        return loan;
    }

    public bool ApproveLoan(Guid loanId, string adminUsername, string? comment = null)
    {
        Loan? loan = Loans.FirstOrDefault(l => l.Id == loanId);

        if (loan is null || loan.Status != LoanStatus.Pending)
        {
            return false;
        }
            

        loan.Status = LoanStatus.Accepted;
        loan.DecisionAt = DateTime.Now;
        loan.ReviewedBy = adminUsername;
        loan.AdminComment = comment;

        loan.RemainingAmount = loan.TotalRepayment;

        return true;
    }

    public bool RejectLoan(Guid loanId, string adminUsername, string? comment = null)
    {
        Loan? loan = Loans.FirstOrDefault(l => l.Id == loanId);

        if (loan is null || loan.Status != LoanStatus.Pending)
        {
            return false;
        }

        loan.Status = LoanStatus.Rejected;
        loan.DecisionAt = DateTime.Now;
        loan.ReviewedBy = adminUsername;
        loan.AdminComment = comment;

        return true;
    }

    public bool SetPending(Guid loanId, string adminUsername, string? comment = null)
    {
        Loan? loan = Loans.FirstOrDefault(l => l.Id == loanId);

        if (loan is null || loan.Status != LoanStatus.Pending)
        {
            return false;
        }

        loan.DecisionAt = DateTime.Now;
        loan.ReviewedBy = adminUsername;
        loan.AdminComment = comment;

        return true;
    }

    public List<Loan> GetUserLoans(string username)
    {
        return Loans.Where(l => l.Username.Equals(username, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public List<Loan> GetActiveLoans()
    {
        return Loans.Where(l => l.Status == LoanStatus.Accepted && l.RemainingAmount > 0).ToList();
    }

    public bool RepayLoan(Guid loanId, decimal amount)
    {
        Loan? loan = Loans.FirstOrDefault(l => l.Id == loanId);

        if (loan is null ||loan.Status != LoanStatus.Accepted || amount <= 0 || amount > loan.RemainingAmount)
        {
            return false;
        }

        loan.RemainingAmount -= amount;
        loan.PaymentsMade++;

        return true;
    }
}