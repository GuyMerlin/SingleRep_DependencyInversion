using SolidWorkshop;
using System;
using System.Collections.Generic;
using System.Text;

public class TaxCalculator : ITaxCalculator
{
    private readonly decimal _rate;
    public TaxCalculator(decimal rate) => _rate = rate;
    public decimal CalculateTax(decimal taxableAmount)
        => Money.Round(taxableAmount * _rate);

}
