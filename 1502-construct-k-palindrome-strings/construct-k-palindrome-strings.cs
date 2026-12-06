public class Solution
{
    public bool CanConstruct(string s, int k)
    {
        var freq = 0;

        foreach (var c in s)
            freq ^= 1 << c;

        return int.PopCount(freq) <= k && k <= s.Length;
    }
}