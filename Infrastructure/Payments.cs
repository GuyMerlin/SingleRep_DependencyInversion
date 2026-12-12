namespace SolidWorkshop;

// SMELL (ISP): a "fat" interface. Every payment method is forced to implement
// all four members, even the ones it has no business supporting.
public interface IPaymentGateway
{
    string Code {  get; } // Add
    bool Pay(decimal amount);
    bool Refund(decimal amount);
    string GenerateReceipt(Guid orderId, decimal amount);
    bool SupportsInstalments();
}

public class CreditCardPayment : IPaymentGateway
{
    public virtual string Code => "CREDITCARD"; // ← add

    public virtual bool Pay(decimal amount)
    {
        Console.WriteLine($"[CARD]    Charging {amount:C} to card ...... approved");
        return true;
    }

    public virtual bool Refund(decimal amount)
    {
        Console.WriteLine($"[CARD]    Refunding {amount:C} ...... approved");
        return true;
    }

    public virtual string GenerateReceipt(Guid orderId, decimal amount)
        => $"Receipt {orderId} - card - {amount:C}";

    public virtual bool SupportsInstalments() => true;
}

// SMELL (LSP): Interac is NOT a credit card. It inherits behaviour it cannot honour,
// so it blows up at runtime the moment anyone treats it as its base type.
public class InteracPayment : CreditCardPayment
{
    public override string Code => "INTERAC";   // ← add

    public override bool Pay(decimal amount)
    {
        Console.WriteLine($"[INTERAC] Transferring {amount:C} ...... approved");
        return true;
    }

    public override bool Refund(decimal amount)
        => throw new NotSupportedException("Interac transfers cannot be refunded.");

    public override bool SupportsInstalments() => false;

    public override string GenerateReceipt(Guid orderId, decimal amount)
        => $"Receipt {orderId} - interac - {amount:C}";
}
