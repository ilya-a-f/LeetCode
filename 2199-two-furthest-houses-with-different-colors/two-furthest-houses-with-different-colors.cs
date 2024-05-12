public class Solution
{
    public int MaxDistance(int[] colors)
    {
        if (colors[0] != colors[^1])
            return colors.Length - 1;
        
        var i1 = Array.FindIndex(colors, c => c != colors[^1]);
        var i2 = Array.FindLastIndex(colors, c => c != colors[0]);
        return Math.Max(colors.Length - i1 - 1, i2);
    }
}