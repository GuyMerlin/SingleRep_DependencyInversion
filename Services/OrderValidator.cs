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
        // Check 2, 3 and 4: Validate each order item.
        foreach (var item in request.Items)
        {
            if (string.IsNullOrWhiteSpace(item.Sku))
                return "Every item needs a SKU.";

            if (item.Quantity <= 0)
                return $"Quantity for {item.Sku} must be greater than zero.";

            if (item.UnitPrice <= 0)
                return $"Unit price for {item.Sku} must be greater than zero.";
        }

        // All validation checks passed.
                return null;

    }
}