public class Solution
{
    public int MinRange(int a, int b, int c)
    {
        var min = Math.Min(a, Math.Min(b, c));
        var max = Math.Max(a, Math.Max(b, c));
        var mid = a + b + c - min - max;

        while (max > min + mid)
            max = min + mid;

        return max - min;
    }
}