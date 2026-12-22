static void ShowSort(int[] a)
{
    Console.WriteLine($"До: [{string.Join(", ", a)}]");
    int comparisons = ArrayAlgos.BubbleSort(a);
    Console.WriteLine($"После: [{string.Join(", ", a)}]");
    Console.WriteLine($"IsSorted = {ArrayAlgos.IsSorted(a)}, сравнений: {comparisons}");
    Console.WriteLine();
}

ShowSort([]);
ShowSort([5]);
ShowSort([1, 2, 3, 4, 5]);
ShowSort([5, 4, 3, 2, 1]);
ShowSort([3, 1, 3, 2, 3]);

int[] a = new int[1000];
for (int i = 0; i < a.Length; i++)
    a[i] = i + 1;
Console.WriteLine($"Сравнений для 1000 элементов: {ArrayAlgos.BubbleSort(a)}");

int[] sorted = { 1, 2, 2, 2, 5, 7 };
int[] values = { 2, 1, 7, 3, 9 };
foreach (int x in values)
    Console.WriteLine($"CountOccurrences({x}) = {ArrayAlgos.CountOccurrences(sorted, x)}");
