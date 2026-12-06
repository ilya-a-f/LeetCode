public class Solution
{
    public bool CanConstruct(string s, int k)
    {
        var freq = 0;

        if (k > s.Length)
            return false;

        foreach (var c in s)
            freq ^= 1 << c;

        return int.PopCount(freq) <= k;
    }
}