public class Solution
{
    public string FindValidPair(string s)
    {
        var freq = new int[10];

        foreach (var c in s)
            freq[c - '0'] += 1;

        for (int i = 1; i < s.Length; i++)
            if (s[i] != s[i - 1] && Check(s[i]) && Check(s[i - 1]))
                return s.Substring(i - 1, 2);

        return string.Empty;

        bool Check(char c) => freq[c - '0'] == c - '0';
    }
}