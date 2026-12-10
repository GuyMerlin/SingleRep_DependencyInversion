using SolidWorkshop;
using System;
using System.Collections.Generic;
using System.Text;

public class ConsoleLogger : IAppLogger
{
    public void Info(string message) => Console.WriteLine($"[LOG]     {message}");
}
