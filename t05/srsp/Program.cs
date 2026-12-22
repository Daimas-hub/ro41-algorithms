using System;
static void Check(string name, long actual, long expected)
{
    if (actual != expected) throw new Exception(name);
    Console.WriteLine($"{name} = {actual}");
}
Check("DigitSum(0)", Rec.DigitSum(0), 0);
Check("DigitSum(7)", Rec.DigitSum(7), 7);
Check("DigitSum(12345)", Rec.DigitSum(12345), 15);
Check("DigitSum(1000)", Rec.DigitSum(1000), 1);
Check("Pow(2,0)", Rec.Pow(2,0), 1);
Check("Pow(2,10)", Rec.Pow(2,10), 1024);
Check("Pow(5,3)", Rec.Pow(5,3), 125);
Check("Pow(7,1)", Rec.Pow(7,1), 7);
Check("Pow(-2,3)", Rec.Pow(-2,3), -8);
Check("Pow(2,40)", Rec.Pow(2,40), 1099511627776);
