public class Solution
{
    public int MaxConsecutive(int bottom, int top, int[] special)
    {
        var result = 0;
        var prev = bottom - 1;

        foreach (var spec in special.Order())
        {
            result = Math.Max(result, spec - prev - 1);
            prev = spec;
        }

        return Math.Max(result, top - special.Max());
    }
}