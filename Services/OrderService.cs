using SolidWorkshop.Domain;

namespace SolidWorkshop;

/// <summary>
/// This class works. It also does eight different jobs, and every new
/// requirement means editing it again. That is the whole problem.
/// </summary>
//private readonly IOrderValidator _validator;

public class OrderService
{
    //private const decimal TaxRate = 0.13m;
    //private readonly List<string> _auditTrail = new();
    private readonly IPriceCalculator _prices;
    private readonly IDiscountCalculator _discounts;
    private readonly ITaxCalculator _tax;
    private readonly IPaymentSelector _payments;
    private readonly IReceiptFormatter _receipts;
    private readonly INotifier _notifier;
    private readonly IAppLogger _logger;

    private readonly IOrderValidator _validator;

    public OrderService(IOrderValidator validator, IPriceCalculator prices,
                        IDiscountCalculator discounts, ITaxCalculator tax,
                        IPaymentSelector payments, IReceiptFormatter receipts,
                        INotifier notifier, IAppLogger logger)
    {
        _validator = validator; _prices = prices;
        _discounts = discounts; _tax= tax;
        _payments= payments;    _receipts= receipts;
        _notifier = notifier;   _logger = logger;

    }
    //public OrderResult PlaceOrder(OrderRequest request)
    //{
    //    // ---- job 1: validation -------------------------------------------
    //    //if (request?.Items == null || request.Items.Count == 0)
    //    //    return Fail("Order must contain at least one item.");

    //    //foreach (var item in request.Items)
    //    //{
    //    //    if (string.IsNullOrWhiteSpace(item.Sku))
    //    //        return Fail("Every item needs a SKU.");
    //    //    if (item.Quantity <= 0)
    //    //        return Fail($"Quantity for {item.Sku} must be greater than zero.");
    //    //    if (item.UnitPrice <= 0)
    //    //        return Fail($"Unit price for {item.Sku} must be greater than zero.");
    //    //}
    //    var validationError = _validator.Validate(request);
    //    if (validationError != null) return Fail(validationError);

    //    // ---- job 2: pricing ----------------------------------------------
    //    decimal subtotal = 0m;
    //    foreach (var item in request.Items)
    //        subtotal += item.Quantity * item.UnitPrice;

    //    // ---- job 3: discounts --------------------------------------------
    //    // SMELL (OCP): every new discount code means editing this switch.
    //    decimal discounted;
    //    var code = request.DiscountCode?.Trim().ToUpperInvariant();
    //    switch (code)
    //    {
    //        case null:
    //        case "":
    //            discounted = subtotal;
    //            break;
    //        case "SAVE10":
    //            discounted = subtotal * 0.90m;
    //            break;
    //        case "VIP":
    //            discounted = subtotal * 0.85m;
    //            break;
    //        default:
    //            return Fail($"Unknown discount code '{request.DiscountCode}'.");
    //    }

    //    // ---- job 4: tax ---------------------------------------------------
    //    var taxable = Round(discounted);
    //    var tax = Round(taxable * TaxRate);
    //    var total = taxable + tax;

    //    // ---- job 5: payment -----------------------------------------------
    //    // SMELL (OCP + DIP): another switch, and the service news up its own
    //    // concrete dependencies, so nothing here can be tested in isolation.
    //    bool paid;
    //    var method = request.PaymentMethod?.Trim().ToUpperInvariant();
    //    switch (method)
    //    {
    //        case "CREDITCARD":
    //            paid = new CreditCardPayment().Pay(total);
    //            break;
    //        case "INTERAC":
    //            paid = new InteracPayment().Pay(total);
    //            break;
    //        default:
    //            return Fail($"Unsupported payment method '{request.PaymentMethod}'.");
    //    }

    //    if (!paid)
    //        return Fail("Payment failed. Order cancelled.");

    //    var orderId = Guid.NewGuid();

    //    // ---- job 6: receipt formatting -------------------------------------
    //    var receipt =
    //        $"Order {orderId}{Environment.NewLine}" +
    //        $"  Subtotal : {subtotal:C}{Environment.NewLine}" +
    //        $"  Discount : {(subtotal - taxable):C}{Environment.NewLine}" +
    //        $"  Tax      : {tax:C}{Environment.NewLine}" +
    //        $"  Total    : {total:C}";

    //    // ---- job 7: notification --------------------------------------------
    //    // SMELL (OCP): SMS and push were "coming later". Later is now, and it
    //    // lands right here, in the middle of the ordering logic.
    //    Console.WriteLine($"[EMAIL]   to {request.CustomerEmail}");
    //    Console.WriteLine(receipt);

    //    // ---- job 8: audit logging --------------------------------------------
    //    // SMELL (DIP): hardwired to the console. Good luck writing this to a file.
    //    Console.WriteLine($"[LOG]     order {orderId} placed for {total:C}");
    //    _auditTrail.Add($"{DateTime.UtcNow:O} order {orderId} {total}");

    //    return new OrderResult
    //    {
    //        Success = true,
    //        OrderId = orderId,
    //        TotalAmount = total,
    //        Message = "Order placed successfully."
    //    };
    //}

    public OrderResult PlaceOrder(OrderRequest request)
    {
        var problem = _validator.Validate(request);                          // job 1
        if (problem != null) return Fail(problem);

        var subtotal = _prices.CalculateSubtotal(request.Items);            // job 2

        if (!_discounts.TryApply(subtotal, request.DiscountCode,            // job 3
                                 out var discountAmount))
            return Fail($"Unknown discount code '{request.DiscountCode}'.");

        var taxable = subtotal - discountAmount;
        var breakdown = new PriceBreakdown                                  // job 4
        {
            Subtotal = subtotal,
            DiscountAmount = discountAmount,
            Tax = _tax.CalculateTax(taxable)
        };

        var gateway = _payments.Resolve(request.PaymentMethod);             // job 5
        if (gateway == null)
            return Fail($"Unsupported payment method '{request.PaymentMethod}'.");
        if (!gateway.Pay(breakdown.Total))
            return Fail("Payment failed. Order cancelled.");

        var orderId = Guid.NewGuid();
        var receipt = _receipts.Format(orderId, breakdown);                 // job 6
        _notifier.Send(request, receipt);                                   // job 7
        _logger.Info($"order {orderId} placed for {breakdown.Total:C}");    // job 8

        return new OrderResult
        {
            Success = true,
            OrderId = orderId,
            TotalAmount = breakdown.Total,
            Message = "Order placed successfully."
        };
    }


    /// <summary>
    /// SMELL (LSP): this compiles, ships, and then throws in production
    /// the first time a support agent refunds an Interac order.
    /// </summary>
    //public RefundResult Refund(Guid orderId, decimal amount, string paymentMethod)
    //{
    //    IPaymentGateway gateway = paymentMethod?.Trim().ToUpperInvariant() == "INTERAC"
    //        ? new InteracPayment()
    //        : new CreditCardPayment();

    //    gateway.Refund(amount);

    //    return new RefundResult { Success = true, Message = $"Refunded {amount:C} for order {orderId}." };
    //}

    private static decimal Round(decimal value)
        => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private static OrderResult Fail(string message)
        => new() { Success = false, Message = message };
}
