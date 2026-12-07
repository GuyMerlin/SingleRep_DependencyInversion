using System;
using System.Collections.Generic;
using System.Text;

namespace SolidWorkshop.Domain
{
    internal class PriceBreakdown
    {
        public decimal Subtotal { get; init; }
        public decimal DiscountAmount {  get; init; }   
        public decimal Taxable => Subtotal - DiscountAmount;
        public decimal Tax {  get; init; }
        public decimal Total => Taxable + Tax;
    }
}
