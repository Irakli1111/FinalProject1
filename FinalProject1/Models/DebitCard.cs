namespace FinalProject1.Models;

internal class DebitCard : BankCard
{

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
class PlusCard : DebitCard
{
    public decimal PlusPoints { get; set; }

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

    public decimal CreditLimit { get; set; }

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
    public override void Print()
    {
        base.Print();
        Console.WriteLine($"Credit Limit: {CreditLimit}");
    }
}