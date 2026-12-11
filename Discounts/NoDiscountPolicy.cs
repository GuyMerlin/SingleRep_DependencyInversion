using SolidWorkshop;
using System;
using System.Collections.Generic;
using System.Text;

public class NoDiscountPolicy : IDiscountPolicy
{
    public bool Handles(string code) => string.IsNullOrWhiteSpace(code);
    public decimal CalculateDiscount(decimal subtotal) => 0m;
}
