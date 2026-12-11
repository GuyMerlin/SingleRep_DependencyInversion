using SolidWorkshop;
using System;
using System.Collections.Generic;
using System.Text;

public class PolicyDiscountCalculator :IDiscountCalculator
{
    private readonly IReadOnlyList<IDiscountPolicy> _policies;

    public PolicyDiscountCalculator(IReadOnlyList<IDiscountPolicy> policies)
        => _policies = policies;

    public bool TryApply(decimal subtotal, string code, out decimal discountAmount)
    {
        discountAmount = 0m;
        foreach (var policy in _policies)
        {
            if (!policy.Handles(code)) continue;
            discountAmount = policy.CalculateDiscount(subtotal);
            return true;            // only ONE discount per order: stop at the first match
        }
        return false;               // unknown code
    }

}
