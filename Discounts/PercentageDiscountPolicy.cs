using SolidWorkshop;
using System;
using System.Collections.Generic;
using System.Text;

public class PercentageDiscountPolicy : IDiscountPolicy
{
    private readonly string _code;
    private readonly decimal _percentage;
    public PercentageDiscountPolicy(string code, decimal percentage)
    {
        _code = code;
        _percentage = percentage;
    }
    public bool Handles(string code)
        => string.Equals(code?.Trim(), _code, StringComparison.OrdinalIgnoreCase);

    public decimal CalculateDiscount(decimal subtotal)
        => Money.Round(subtotal * _percentage);

}
