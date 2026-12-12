
using SolidWorkshop;

var discountPolicies = new List<IDiscountPolicy>
{
    new NoDiscountPolicy(),
    new PercentageDiscountPolicy("SAVE10", 0.10m),
    new PercentageDiscountPolicy("VIP", 0.15m)
};

var paymentMethods = new List<IPaymentGateway>
{
    new CreditCardPayment(),
    new InteracPayment()
};

var service = new OrderService(
    validator: new OrderValidator(),
    prices: new PriceCalculator(),
    discounts: new PolicyDiscountCalculator(discountPolicies),
    tax: new TaxCalculator(rate: 0.13m),
    payments: new PaymentMethodRegistry(paymentMethods),
    receipts: new ReceiptFormatter(),
    notifier: new EmailNotifier(),
    logger: new ConsoleLogger()
);

var items = new List<OrderItem>
{
    new() { Sku = "SKU-A", Quantity = 2, UnitPrice = 25.00m },
    new() { Sku = "SKU-B", Quantity = 1, UnitPrice = 10.00m }
};

foreach (var code in new[] { null, "SAVE10", "VIP" })
{
    var result = service.PlaceOrder(new OrderRequest
    {
        Items = items,
        DiscountCode = code,
        PaymentMethod = "CREDITCARD",
        CustomerEmail = "learner@example.com",
        PreferredChannel = "EMAIL"
    });

    Console.WriteLine(
        $"=> {code ?? "none"}: {result.Message} total={result.TotalAmount:C}"
    );
}

//using SolidWorkshop;
////namespace SolidWorkshop;
//var service = new OrderService(
//    validator: new OrderValidator(),
//    prices: new PriceCalculator(),
//    //discounts: new DiscountCalculator(),
//    tax: new TaxCalculator(rate: 0.13m),
//    payments: new PaymentSelector(),
//    receipts: new ReceiptFormatter(),
//    notifier: new EmailNotifier(),
//    logger: new ConsoleLogger());

//var validator = new OrderValidator();
////var service = new OrderService(validator);

//var request = new OrderRequest
//{
//    Items =
//    {
//        new OrderItem { Sku = "SKU-A", Quantity = 2, UnitPrice = 25.00m },
//        new OrderItem { Sku = "SKU-B", Quantity = 1, UnitPrice = 10.00m }
//    },
//    DiscountCode = "SAVE10",
//    PaymentMethod = "CREDITCARD",
//    CustomerEmail = "learner@example.com",
//    CustomerPhone = "+1-555-0100",
//    PreferredChannel = "EMAIL"
//};

//Console.WriteLine("=== Placing order ===");
//var result = service.PlaceOrder(request);
//Console.WriteLine($"=> {result.Message}  total={result.TotalAmount:C}");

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
