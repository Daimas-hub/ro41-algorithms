static void Check(string method, object expected, object actual)
{
    string result = expected.Equals(actual) ? "OK" : "FAIL";
    Console.WriteLine($"{method}: ожидалось «{expected}», получено «{actual}» — {result}");
}

static void Test(string s, int words, bool palindrome, string initials)
{
    Console.WriteLine($"Вход: «{s}»");
    Check("CountWords", words, TextTools.CountWords(s));
    Check("IsPalindrome", palindrome, TextTools.IsPalindrome(s));
    Check("Initials", initials, TextTools.Initials(s));
    Check("Repeat (n = 2)", s + s, TextTools.Repeat(s, 2));
    Console.WriteLine();
}

Test("", 0, true, "");
Test("   ", 0, true, "");
Test(" a  b ", 2, false, "A. B.");
Test("А роза упала на лапу Азора", 6, true, "А. Р. У. Н. Л. А.");
Test("Ахметов Ерлан", 2, false, "А. Е.");
