public class Solution
{
    public int MaxDistance(Span<int> colors)
    {       
        var i = colors.IndexOfAnyExcept(colors[0]);
        var j = colors.LastIndexOfAnyExcept(colors[0]);
        return Math.Max(colors.Length - i - 1, j);
    }
}