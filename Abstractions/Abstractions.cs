using SolidWorkshop.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace SolidWorkshop;
public interface IOrderValidator
{
    // Returns null when the request is valid, otherwise the reason it is not.
    string Validate(OrderRequest request);

}
public interface IPriceCalculator
{
    decimal CalculateSubtotal(IEnumerable<OrderItem> items);
}
public interface IDiscountCalculator
{
    bool TryApply(decimal subtotal, string code, out decimal discountAmount);
}
public interface IDiscountPolicy
{
    bool Handles(string code);
    decimal CalculateDiscount(decimal subtotal);
}
public interface ITaxCalculator
{
    decimal CalculateTax(decimal taxableAmount);
}
public interface IPaymentSelector
{
    /// Returns null when the method is not supported.
    IPaymentGateway Resolve(string paymentMethod);
}

public interface IReceiptFormatter
{
    string Format(Guid orderId, PriceBreakdown breakdown);
}

public interface INotifier
{
    void Send(OrderRequest request, string receipt);
}

public interface IAppLogger
{
    void Info(string message);
}



