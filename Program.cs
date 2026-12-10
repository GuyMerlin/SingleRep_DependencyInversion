using SolidWorkshop;

var service = new OrderService(
    validator: new OrderValidator(),
    prices: new PriceCalculator(),
    discounts: new DiscountCalculator(),
    tax: new TaxCalculator(rate: 0.13m),
    payments: new PaymentSelector(),
    receipts: new ReceiptFormatter(),
    notifier: new EmailNotifier(),
    logger: new ConsoleLogger());

var validator = new OrderValidator();
//var service = new OrderService(validator);

var request = new OrderRequest
{
    Items =
    {
        new OrderItem { Sku = "SKU-A", Quantity = 2, UnitPrice = 25.00m },
        new OrderItem { Sku = "SKU-B", Quantity = 1, UnitPrice = 10.00m }
    },
    DiscountCode = "SAVE10",
    PaymentMethod = "CREDITCARD",
    CustomerEmail = "learner@example.com",
    CustomerPhone = "+1-555-0100",
    PreferredChannel = "EMAIL"
};

Console.WriteLine("=== Placing order ===");
var result = service.PlaceOrder(request);
Console.WriteLine($"=> {result.Message}  total={result.TotalAmount:C}");

//Console.WriteLine();
//Console.WriteLine("=== Refunding a card order (works) ===");
////Console.WriteLine(service.Refund(result.OrderId, result.TotalAmount, "CREDITCARD").Message);

//Console.WriteLine();
//Console.WriteLine("=== Refunding an Interac order (boom) ===");
//try
//{
//    //service.Refund(result.OrderId, result.TotalAmount, "INTERAC");
//}
//catch (NotSupportedException ex)
//{
//    Console.WriteLine($"!! {ex.GetType().Name}: {ex.Message}");
//}
