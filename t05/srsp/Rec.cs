using System;

public static class Rec
{
    public static int DigitSum(int n)
    {
        if (n < 0) throw new ArgumentOutOfRangeException(nameof(n));

        // Базовый случай: у однозначного числа сумма цифр равна самому числу.
        if (n < 10) return n;

        return n % 10 + DigitSum(n / 10);
    }

    public static long Pow(int x, int n)
    {
        if (n < 0) throw new ArgumentOutOfRangeException(nameof(n));

        // Базовый случай: при нулевом показателе возвращаем единицу.
        if (n == 0) return 1;

        long half = Pow(x, n / 2);
        return checked(n % 2 == 0 ? half * half : half * half * x);
    }
}
