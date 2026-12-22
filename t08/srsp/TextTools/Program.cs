static void Check<T>(string method, T expected, T actual)
{
    bool ok = Equals(expected, actual);
    Console.WriteLine($"{method}: ожидалось «{expected}», получено «{actual}» — {(ok ? "OK" : "FAIL")}");
    if (!ok) Environment.ExitCode = 1;
}

static void Test(string s, int words, bool palindrome, string initials, string repeated)
{
    Console.WriteLine($"Вход: «{s}» (длина {s.Length})");
    Check("CountWords", words, TextTools.CountWords(s));
    Check("IsPalindrome", palindrome, TextTools.IsPalindrome(s));
    Check("Initials", initials, TextTools.Initials(s));
    Check("Repeat (n = 2)", repeated, TextTools.Repeat(s, 2));
    Console.WriteLine();
}

// Пустая последовательность символов читается одинаково в обе стороны.
Test("", 0, true, "", "");
Test("   ", 0, true, "", "      ");
Test(" a  b ", 2, false, "A. B.", " a  b  a  b ");
Test("А роза упала на лапу Азора", 6, true, "А. Р. У. Н. Л. А.",
     "А роза упала на лапу АзораА роза упала на лапу Азора");
Test("Ахметов Ерлан", 2, false, "А. Е.", "Ахметов ЕрланАхметов Ерлан");
Console.WriteLine("Вход: «Ахметов Ерлан Серикұлы»");
Check("Initials", "А. Е. С.", TextTools.Initials("Ахметов Ерлан Серикұлы"));
