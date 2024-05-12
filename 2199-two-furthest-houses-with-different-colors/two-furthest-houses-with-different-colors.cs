public class Solution
{
    public int MaxDistance(int[] colors)
    {       
        var i = colors.AsSpan().IndexOfAnyExcept(colors[0]);
        var j = colors.AsSpan().LastIndexOfAnyExcept(colors[0]);
        return Math.Max(colors.Length - i - 1, j);
    }
}