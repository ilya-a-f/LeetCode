public class Solution
{
    public string FindValidPair(string s)
    {
        var freq = new int['9' + 1];
        foreach (var c in s)
            freq[c] += 1;

        for (int i = 0, j = 1; j < s.Length; i++, j++)
        {
            if (s[i] != s[j] &&
                s[i] - '0' == freq[s[i]] &&
                s[j] - '0' == freq[s[j]])
            return s.Substring(i, 2);
        }

        return string.Empty;
    }
}