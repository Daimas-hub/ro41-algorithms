public static class ArrayAlgos
{
    public static bool IsSorted(int[] a)
    {
        for (int i = 1; i < a.Length; i++)
            if (a[i - 1] > a[i])
                return false;
        return true;
    }

    public static int BubbleSort(int[] a)
    {
        int comparisons = 0;
        for (int end = a.Length - 1; end > 0; end--)
        {
            bool swapped = false;
            for (int i = 0; i < end; i++)
            {
                comparisons++;
                if (a[i] > a[i + 1])
                {
                    (a[i], a[i + 1]) = (a[i + 1], a[i]);
                    swapped = true;
                }
            }
            if (!swapped) break;
        }
        return comparisons;
    }

    public static int CountOccurrences(int[] sortedA, int x)
    {
        int first = Bound(sortedA, x, false);
        int afterLast = Bound(sortedA, x, true);
        return afterLast - first;
    }

    // Ищем первую позицию со значением >= x, а при upper — строго > x.
    private static int Bound(int[] a, int x, bool upper)
    {
        int lo = 0, hi = a.Length;
        while (lo < hi)
        {
            int mid = lo + (hi - lo) / 2;
            if (a[mid] < x || (upper && a[mid] == x))
                lo = mid + 1;
            else
                hi = mid;
        }
        return lo;
    }
}
