using System.Text;

public static class TextTools
{
    public static int CountWords(string s)
    {
        int count = 0;
        for (int i = 0; i < s.Length; i++)
            if (!char.IsWhiteSpace(s[i]) && (i == 0 || char.IsWhiteSpace(s[i - 1])))
                count++;
        return count;
    }

    public static bool IsPalindrome(string s)
    {
        int left = 0, right = s.Length - 1;
        while (left < right)
        {
            if (char.IsWhiteSpace(s[left])) { left++; continue; }
            if (char.IsWhiteSpace(s[right])) { right--; continue; }
            if (char.ToUpperInvariant(s[left]) != char.ToUpperInvariant(s[right]))
                return false;
            left++;
            right--;
        }
        return true;
    }

    public static string Initials(string fullName)
    {
        var result = new StringBuilder();
        foreach (string word in fullName.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
        {
            if (result.Length > 0) result.Append(' ');
            result.Append(char.ToUpperInvariant(word[0])).Append('.');
        }
        return result.ToString();
    }

    public static string Repeat(string s, int n)
    {
        var result = new StringBuilder();
        for (int i = 0; i < n; i++)
            result.Append(s);
        return result.ToString();
    }
}
