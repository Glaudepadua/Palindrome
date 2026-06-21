using System;

public class Program
{
    public static void Main(string[] args)
    {
        string s = Console.ReadLine();
        Console.WriteLine(LongestPalindrome(s));
    }

    public static string LongestPalindrome(string s)
    {
        if (string.IsNullOrEmpty(s) || s.Length < 2)
            return s;

        int start = 0, maxLen = 1;

        for (int i = 0; i < s.Length; i++)
        {
            // Caso 1: palíndromo de tamanho ímpar
            Expand(s, i, i, ref start, ref maxLen);

            // Caso 2: palíndromo de tamanho par
            Expand(s, i, i + 1, ref start, ref maxLen);
        }

        return s.Substring(start, maxLen);
    }

    private static void Expand(string s, int left, int right, ref int start, ref int maxLen)
    {
        while (left >= 0 && right < s.Length && s[left] == s[right])
        {
            int currentLen = right - left + 1;
            if (currentLen > maxLen)
            {
                maxLen = currentLen;
                start = left;
            }

            left--;
            right++;
        }
    }
}