public class Solution
{
    public bool CanConstruct(string s, int k)
    {
        if (k > s.Length)
            return false;

        var freq = 0;

        foreach (var c in s)
            freq ^= 1 << c;

        return int.PopCount(freq) <= k;
    }
}