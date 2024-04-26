public class Solution
{
    public int MinimizedStringLength(string s)
    {
        var hash = 0;

        foreach (var c in s)
            hash |= 1 << c;

        return int.PopCount(hash);
    }
}