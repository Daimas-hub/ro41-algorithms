static void ShowSort(int[] a)
{
    Console.WriteLine($"До: {{{string.Join(", ", a)}}}, IsSorted = {ArrayAlgos.IsSorted(a)}");
    int comparisons = ArrayAlgos.BubbleSort(a);
    Console.WriteLine($"После: {{{string.Join(", ", a)}}}, IsSorted = {ArrayAlgos.IsSorted(a)}");
    Console.WriteLine($"Сравнений: {comparisons}");
    Console.WriteLine();
}

ShowSort([]);
ShowSort([5]);
ShowSort([1, 2, 3, 4, 5]);
ShowSort([5, 4, 3, 2, 1]);
ShowSort([3, 1, 3, 2, 3]);

int[] ascending = new int[1000];
for (int i = 0; i < ascending.Length; i++) ascending[i] = i + 1;
int count = ArrayAlgos.BubbleSort(ascending);
Console.WriteLine($"Массив 1…1000: сравнений {count}, ожидалось 999");
if (count != 999) Environment.ExitCode = 1;

int[] sorted = [1, 2, 2, 2, 5, 7];
Console.WriteLine($"Поиск в {{{string.Join(", ", sorted)}}}");
foreach (var (x, expected) in new[] { (2, 3), (1, 1), (7, 1), (3, 0), (9, 0) })
{
    int actual = ArrayAlgos.CountOccurrences(sorted, x);
    Console.WriteLine($"CountOccurrences(x = {x}) = {actual}, ожидалось {expected}");
    if (actual != expected) Environment.ExitCode = 1;
}
