public class Solution
{
    public int MaxDistance(ReadOnlySpan<int> colors)
    {
        if (colors[0] != colors[^1])
            return colors.Length - 1;
        
        var i1 = colors.IndexOfAnyExcept(colors[0]);
        var i2 = colors.LastIndexOfAnyExcept(colors[0]);
        return Math.Max(colors.Length - i1 - 1, i2);
    }
}