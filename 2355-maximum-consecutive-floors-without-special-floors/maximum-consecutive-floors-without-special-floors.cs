public class Solution
{
    public int MaxConsecutive(int bottom, int top, int[] special)
    {
        Array.Sort(special);
        var next = special.Append(top + 1);
        var prev = special.Prepend(bottom - 1);
        return next.Zip(prev, (a, b) => a - b).Max() - 1;
    }
}