namespace FinalProject1.Models;

internal enum LoanStatus
{
    Accepted,
    Pending,
    Rejected,
}

internal class Loan
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Username { get; set; } = "";

    public Guid CardId { get; set; }

    public decimal Amount { get; set; }

    public int Years { get; set; }

    public decimal InterestRate { get; set; } = 8m;

    public decimal MonthlyIncome { get; set; }

    public decimal MonthlyPayment { get; set; }

    public decimal TotalRepayment { get; set; }

    public decimal RemainingAmount { get; set; }

    public LoanStatus Status { get; set; } = LoanStatus.Pending;

    public DateTime RequestedAt { get; set; } = DateTime.Now;

    public DateTime? DecisionAt { get; set; }

    public string? ReviewedBy { get; set; }

    public string? AdminComment { get; set; }

    public int TotalPayments { get; set; }

    public int PaymentsMade { get; set; }

    public decimal CalculateMonthlyPayment()
    {
        int months = Years * 12;

        if (months <= 0)
        {
            return 0;
        }

        decimal monthlyRate = InterestRate / 100m / 12m;

        if (monthlyRate == 0)
        {
            return Math.Round(Amount / months, 2);
        }

        double rate = (double)monthlyRate;

        double payment = (double)Amount * rate * Math.Pow(1 + rate, months) / (Math.Pow(1 + rate, months) - 1);

        return Math.Round((decimal)payment, 2);
    }

    public void CalculateLoan()
    {
        MonthlyPayment = CalculateMonthlyPayment();

        TotalPayments = Years * 12;

        TotalRepayment = MonthlyPayment * TotalPayments;

        RemainingAmount = TotalRepayment;
    }

    public bool IsGoodForUser()
    {
        if (MonthlyIncome <= 0)
        {
            return false;
        }

        return MonthlyPayment <= MonthlyIncome * 0.30m;
    }
}