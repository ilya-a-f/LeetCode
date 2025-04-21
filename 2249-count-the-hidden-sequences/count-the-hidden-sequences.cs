public class Solution
{
    public int NumberOfArrays(int[] differences, int lower, int upper)
    {
        var cur = 0;
        var max = 0;
        var min = 0;

        foreach (var difference in differences)
        {
            cur += difference;
            max = Math.Max(max, cur);
            min = Math.Min(min, cur);

            if (max - min > upper - lower)
                break;
        }

        var result = upper - lower - max + min + 1;
        return Math.Max(0, result);
    }
}