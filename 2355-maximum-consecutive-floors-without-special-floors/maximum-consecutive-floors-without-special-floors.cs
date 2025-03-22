public class Solution
{
    public int MaxConsecutive(int bottom, int top, int[] special)
    {
        var result = 0;
        var prev = bottom - 1;

        foreach (var floor in special.Order())
        {
            result = Math.Max(result, floor - prev - 1);
            prev = floor;
        }

        return Math.Max(result, top - prev);
    }
}