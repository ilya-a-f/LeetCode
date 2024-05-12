public class Solution
{
    public int MaxDistance(ReadOnlySpan<int> colors)
    {       
        var i1 = colors.IndexOfAnyExcept(colors[0]);
        var i2 = colors.LastIndexOfAnyExcept(colors[0]);
        return Math.Max(colors.Length - i1 - 1, i2);
    }
}