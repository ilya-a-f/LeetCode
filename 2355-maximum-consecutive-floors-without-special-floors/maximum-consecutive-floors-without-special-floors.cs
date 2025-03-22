public class Solution
{
    public int MaxConsecutive(int bottom, int top, int[] special)
    {
        Array.Sort(special);
        var next = special.Append(++top);
        var prev = special.Prepend(--bottom);
        return next.Zip(prev, (a, b) => a - b - 1).Max();
    }
}