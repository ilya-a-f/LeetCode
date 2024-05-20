public class Solution
{
    public int MaxArea(ReadOnlySpan<int> height)
    {
        var result = 0;

        while (!height.IsEmpty)
        {
            var min = Math.Min(height[0], height[^1]);
            result = Math.Max(result, min * (height.Length - 1));

            if (height[0] <= height[^1])
                height = height[1..];
            else
                height = height[..^1];
        }

        return result;
    }
}