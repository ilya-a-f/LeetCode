public class Solution
{
    public int Trap(int[] height)
    {
        var result = 0;
        var maxLeft = new int[height.Length];
        var maxRight = new int[height.Length];

        for (var i = 0; i < height.Length; i++)
            maxLeft[i] = Math.Max(maxLeft.ElementAtOrDefault(i - 1), height[i]);

        for (var i = height.Length - 1; i >= 0; i--)
            maxRight[i] = Math.Max(maxRight.ElementAtOrDefault(i + 1), height[i]);

        for (var i = 0; i < height.Length; i++)
            result += Math.Min(maxLeft[i], maxRight[i]) - height[i];

        return result;
    }
}