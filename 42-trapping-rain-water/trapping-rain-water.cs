public class Solution
{
    public int Trap(int[] height)
    {
        var maxLefts = new int[height.Length];
        var maxRights = new int[height.Length];
        int maxLeft = 0, maxRight = 0, result = 0;

        for (var i = 0; i < height.Length; i++)
            maxLefts[i] = maxLeft = Math.Max(maxLeft, height[i]);

        for (var i = height.Length - 1; i >= 0; i--)
            maxRights[i] = maxRight = Math.Max( maxRight, height[i]);

        for (var i = 0; i < height.Length; i++)
            result += Math.Min(maxLefts[i], maxRights[i]) - height[i];

        return result;
    }
}