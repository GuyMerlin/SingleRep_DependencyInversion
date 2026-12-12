using SolidWorkshop;
using System;
using System.Collections.Generic;
using System.Text;

public class PaymentMethodRegistry : IPaymentSelector
{
    private readonly IReadOnlyList<IPaymentGateway> _methods;

    public PaymentMethodRegistry(IReadOnlyList<IPaymentGateway> methods)
        => _methods = methods;

    public IPaymentGateway Resolve(string paymentMethod)
        => _methods.FirstOrDefault(m =>
               string.Equals(m.Code, paymentMethod?.Trim(), StringComparison.OrdinalIgnoreCase));
}
