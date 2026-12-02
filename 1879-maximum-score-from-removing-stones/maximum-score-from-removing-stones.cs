public class Solution
{
    public int MaximumScore(int a, int b, int c)
    {
        var max = Math.Max(a, Math.Max(b, c));
        var min = Math.Min(a, Math.Min(b, c));
        var mid = a + b + c - max - min;
        var op1 = (min + mid + max) / 2;
        var op2 = min + mid;
        return Math.Min(op1, op2);
    }
}