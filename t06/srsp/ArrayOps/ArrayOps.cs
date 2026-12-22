public static class ArrayOps
{
    public static int Sum(int[] a)
    {
        int sum = 0;
        foreach (int value in a)
            sum += value;
        return sum;
    }

    public static int IndexOfMin(int[] a)
    {
        if (a.Length == 0) return -1;

        int minIndex = 0;
        // Строгое сравнение сохраняет индекс первого минимума.
        for (int i = 1; i < a.Length; i++)
            if (a[i] < a[minIndex])
                minIndex = i;
        return minIndex;
    }

    public static int CountGreater(int[] a, int x)
    {
        int count = 0;
        foreach (int value in a)
            if (value > x)
                count++;
        return count;
    }

    public static void Reverse(int[] a)
    {
        for (int i = 0; i < a.Length / 2; i++)
        {
            int j = a.Length - 1 - i;
            (a[i], a[j]) = (a[j], a[i]);
        }
    }
}
