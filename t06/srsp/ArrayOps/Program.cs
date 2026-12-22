static void Show(int[] a)
{
    Console.WriteLine($"Исходный массив: {{{string.Join(", ", a)}}}");
    Console.WriteLine($"Sum = {ArrayOps.Sum(a)}");
    Console.WriteLine($"IndexOfMin = {ArrayOps.IndexOfMin(a)}");
    Console.WriteLine($"CountGreater (x = 2) = {ArrayOps.CountGreater(a, 2)}");
    ArrayOps.Reverse(a);
    Console.WriteLine($"После Reverse: {{{string.Join(", ", a)}}}");
    Console.WriteLine();
}

Show([4, 1, 7, 3, 9]);
Show([5]);
Show([-2, -7, -4]);
Show([2, 2, 2]);
