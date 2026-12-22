using System.Text;

public static class TextTools
{
    public static int CountWords(string s)
    {
        return s.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
    }

    public static bool IsPalindrome(string s)
    {
        s = s.Replace(" ", "").ToLowerInvariant();
        for (int i = 0; i < s.Length / 2; i++)
            if (s[i] != s[s.Length - 1 - i])
                return false;
        return true;
    }

    public static string Initials(string fullName)
    {
        string result = "";
        foreach (string word in fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            result += char.ToUpperInvariant(word[0]) + ". ";
        return result.TrimEnd();
    }

    public static string Repeat(string s, int n)
    {
        var sb = new StringBuilder();
        for (int i = 0; i < n; i++)
            sb.Append(s);
        return sb.ToString();
    }
}
