public class Solution
{
    public int MaxConsecutive(int bottom, int top, int[] special)
    {
        var ordered = special.Concat([top + 1, bottom - 1]).Order().ToList();
        return ordered.Skip(1).Zip(ordered).Max(p => p.First - p.Second - 1);
    }
}