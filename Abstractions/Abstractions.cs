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
    decimal CalculateSubtotla(IEnumerable<OrderItem> items);
}
public interface IDiscountCalculator
{
    bool TryApply(decimal subtotal, string code, out decimal discountAmount);
}