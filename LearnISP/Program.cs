// See https://aka.ms/new-console-template for more information
Console.WriteLine("Learn Interface Sagregation Principle");

public interface IPrinter { void Print(); }
public interface IScanner { void Scan(); }
public interface IFax { void Fax(); }

// Adheres to ISP: Only implements printing
public class BasicPrinter : IPrinter
{
    public void Print() { /* Logic */ }
}

// Adheres to ISP: Implements multiple interfaces as needed
public class MultiFunctionPrinter : IPrinter, IScanner, IFax
{
    public void Print() { /* Logic */ }
    public void Scan() { /* Logic */ }
    public void Fax() { /* Logic */ }
}
