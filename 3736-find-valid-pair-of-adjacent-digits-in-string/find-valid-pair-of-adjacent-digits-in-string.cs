public class Solution
{
    public string FindValidPair(string s)
    {
        var freq = new int[10];

        foreach (var c in s)
            freq[c - '0'] += 1;

        for (int i = 0, j = 1; j < s.Length; i++, j++)
            if (s[i] != s[j] && Check(s[i]) && Check(s[j]))
                return s.Substring(i, 2);

        return string.Empty;

        bool Check(char c) => freq[c - '0'] == c - '0';
    }
}