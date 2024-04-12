public class Solution
{
    public int Trap(int[] height)
    {
        var maxLeft = 0;
        var maxLefts = new int[height.Length];

        for (var i = 0; i < height.Length; i++)
        {
            maxLefts[i] = maxLeft;
            maxLeft = Math.Max(maxLeft, height[i]);
        }

        var maxRight = 0;
        var maxRights = new int[height.Length];

        for (var i = height.Length - 1; i >= 0; i--)
        {
            maxRights[i] = maxRight;
            maxRight = Math.Max(maxRight, height[i]);
        }

        var result = 0;

        for (var i = 0; i < height.Length; i++)
        {
            maxLeft = maxLefts[i];
            maxRight = maxRights[i];
            result += Math.Max(0, Math.Min(maxLeft, maxRight) - height[i]);
        }

        return result;
    }
}