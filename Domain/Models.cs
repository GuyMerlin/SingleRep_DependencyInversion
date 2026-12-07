namespace SolidWorkshop;

public class OrderItem
{
    public string Sku { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public class OrderRequest
{
    public List<OrderItem> Items { get; set; } = new();
    public string DiscountCode { get; set; }      // null, "SAVE10" or "VIP"
    public string PaymentMethod { get; set; }     // "CREDITCARD" or "INTERAC"
    public string CustomerEmail { get; set; }
    public string CustomerPhone { get; set; }
    public string PreferredChannel { get; set; }  // "EMAIL", "SMS", "PUSH"
}

public class OrderResult
{
    public bool Success { get; set; }
    public Guid OrderId { get; set; }
    public decimal TotalAmount { get; set; }
    public string Message { get; set; }
}

public class RefundResult
{
    public bool Success { get; set; }
    public string Message { get; set; }
}
