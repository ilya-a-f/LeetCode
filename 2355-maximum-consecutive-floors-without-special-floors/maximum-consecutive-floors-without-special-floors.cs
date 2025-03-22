public class Solution
{
    public int MaxConsecutive(int bottom, int top, int[] special)
    {
        Array.Sort(special);
        var next = special.Append(top + 1);
        var prev = special.Prepend(bottom - 1);
        return next.Zip(prev).Max(p => p.First - p.Second) - 1;
    }
}