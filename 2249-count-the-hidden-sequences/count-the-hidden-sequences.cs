public class Solution
{
    public int NumberOfArrays(int[] differences, int lower, int upper)
    {
        var cur = 0;
        var max = 0;
        var min = 0;
        var n = differences.Length;

        for (var i = 0; i < n && max - min <= upper - lower; i++)
        {
            cur += differences[i];
            max = Math.Max(max, cur);
            min = Math.Min(min, cur);
        }

        var result = upper - lower - max + min + 1;
        return Math.Max(0, result);
    }
}