public class Solution
{
    public int NumberOfArrays(int[] differences, int lower, int upper)
    {
        var cur = 0L;
        var max = 0L;
        var min = 0L;

        foreach (var difference in differences)
        {
            cur += difference;
            max = Math.Max(max, cur);
            min = Math.Min(min, cur);
        }

        return (int)Math.Max(0, upper - lower - max + min + 1);
    }
}