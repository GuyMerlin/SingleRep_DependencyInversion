using SolidWorkshop;
using System;
using System.Collections.Generic;
using System.Text;

public class EmailNotifier : INotifier
{
    public void Send(OrderRequest request, string receipt)
    {
        Console.WriteLine($"[EMAIL] to {request.CustomerEmail}");
        Console.WriteLine(receipt);
    }
}  