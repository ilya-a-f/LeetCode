public class Solution
{
    public int Trap(int[] height)
    {
        var maxLeft = 0;
        var maxRight = 0;

        var maxLefts = Enumerable.Range(0, height.Length)
            .Select(i => maxLeft = Math.Max(height[i], maxLeft))
            .ToArray();

        var maxRights = Enumerable.Range(0, height.Length)
            .Reverse()
            .Select(i => maxRight = Math.Max(height[i], maxRight))
            .Reverse()
            .ToArray();

        return height
            .Zip(maxLefts, maxRights)
            .Sum(p => Math.Min(p.Second, p.Third) - p.First);
    }
}