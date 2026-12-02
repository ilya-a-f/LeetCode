public class Solution
{
    public int MaximumScore(int a, int b, int c)
    {
        var max = Math.Max(a, Math.Max(b, c));
        var min = Math.Min(a, Math.Min(b, c));
        var mid = a + b + c - max - min;

        if (max <= min + mid)
            return (min + mid + max) / 2;
        else
            return min + mid;
    }
}