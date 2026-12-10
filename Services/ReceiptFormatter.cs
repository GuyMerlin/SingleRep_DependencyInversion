using SolidWorkshop.Domain;
using SolidWorkshop;
using System;
using System.Collections.Generic;
using System.Text;
public class ReceiptFormatter : IReceiptFormatter
{
    public string Format(Guid orderId, PriceBreakdown b)
        => $"Order {orderId}{Environment.NewLine}" +
           $"  Subtotal : {b.Subtotal:C}{Environment.NewLine}" +
           $"  Discount : {b.DiscountAmount:C}{Environment.NewLine}" +
           $"  Tax      : {b.Tax:C}{Environment.NewLine}" +
           $"  Total    : {b.Total:C}";
}