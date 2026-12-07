using SolidWorkshop;
using System;
using System.Collections.Generic;
using System.Text;
public class PriceCalculator : IPriceCalculator
{
    public decimal CalculateSubtotal(IEnumerable<OrderItem> items)
    {
        decimal subtotal = 0m;
        foreach (var item in items)
            subtotal += item.Quantity * item.UnitPrice;
        return Money.Round(subtotal);
    }
}

public static class Money
{
    public static decimal Round(decimal value)
        => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
