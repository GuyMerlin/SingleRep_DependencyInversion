using SolidWorkshop;
using System;
using System.Collections.Generic;
using System.Text;

public class OrderValidator : IOrderValidator
{
    public string Validate(OrderRequest request)
    {
        if (request?.Items == null || request.Items.Count == 0)
            return " Order must contain at least one item.";
        // ...the three checks inside the foreach loop, moved from OrderService...
             return null;

    }
}