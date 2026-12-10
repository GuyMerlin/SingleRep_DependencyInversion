using SolidWorkshop;
using System;
using System.Collections.Generic;
using System.Text;

public class PaymentSelector : IPaymentSelector
{
    public IPaymentGateway Resolve(string paymentMethod) => paymentMethod?.Trim().ToUpperInvariant()
        switch
    {
        "CREDITCARD" => new CreditCardPayment(),
        "INTERAC" => new InteracPayment(),
        _ => null
    };
}