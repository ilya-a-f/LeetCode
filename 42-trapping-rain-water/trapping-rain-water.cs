public class Solution
{
    public int Trap(int[] height)
    {
        var maxLefts = new int[height.Length];
        var maxRights = new int[height.Length];
        int maxLeft = 0, maxRight = 0, result = 0;

        for (var i = 0; i < height.Length; i++)
            maxLeft = Math.Max(maxLefts[i] = maxLeft, height[i]);

        for (var i = height.Length - 1; i >= 0; i--)
            maxRight = Math.Max(maxRights[i] = maxRight, height[i]);

        for (var i = 0; i < height.Length; i++)
            result += Math.Max(0, Math.Min(maxLefts[i], maxRights[i]) - height[i]);

        return result;
    }
}