using System;
using System.Collections.Generic;
using System.Text;
using SolidWorkshop;

public class DiscountCalculator : IDiscountCalculator
{
    public bool TryApply(decimal subtotal, string code, out decimal discountAmount)
    {
        discountAmount = 0m;
        switch (code?.Trim().ToUpperInvariant())
        {
            case null:
            case "": return true;
            case "SAVE10": discountAmount = Money.Round(subtotal * 0.10m); return true;
            case "VIP": discountAmount = Money.Round(subtotal * 0.15m); return true;
            default: return false;   // unknown code
        }
    }
}

