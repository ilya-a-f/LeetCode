public class Solution
{
    public bool CanConstruct(string s, int k)
    {
        if (k > s.Length)
            return false;

        if (k == s.Length)
            return true;

        var freq = new int['z' - 'a' + 1];

        foreach (var c in s)
            freq[c - 'a'] += 1;

        var odd = 0;

        foreach (var f in freq)
            odd += int.IsOddInteger(f) ? 1 : 0;

        if (odd > k)
            return false;

        return true;
    }
}