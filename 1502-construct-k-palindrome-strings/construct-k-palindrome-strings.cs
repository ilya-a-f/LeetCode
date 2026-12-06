public class Solution
{
    public bool CanConstruct(string s, int k)
    {
        var odd = 0;
        Span<int> freq = stackalloc int['z' - 'a' + 1];

        foreach (var c in s)
        {
            var f = freq[c - 'a'] += 1;
            odd += int.IsOddInteger(f) ? +1 : -1;
        }

        if (k == s.Length || k < s.Length && odd <= k)
            return true;
        else
            return false;
    }
}