public static class Rec
{
    public static int DigitSum(int n)
    {
        if (n < 0) throw new ArgumentOutOfRangeException(nameof(n));
        // Базовый случай: одна цифра.
        if (n < 10) return n;
        return n % 10 + DigitSum(n / 10);
    }

    public static long Pow(int x, int n)
    {
        if (n < 0) throw new ArgumentOutOfRangeException(nameof(n));
        // Базовый случай: нулевая степень.
        if (n == 0) return 1;
        return x * Pow(x, n - 1);
    }
}
