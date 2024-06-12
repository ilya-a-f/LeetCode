public class Solution
{
    public void SortColors(int[] nums)
    {
        Span<int> colors = stackalloc int[3];

        foreach (var num in nums)
            colors[num]++;

        Span<int> red = nums.AsSpan(0, colors[0]);
        Span<int> white = nums.AsSpan(colors[0], colors[1]);
        Span<int> blue = nums.AsSpan(colors[0] + colors[1]);

        red.Fill(0);
        white.Fill(1);
        blue.Fill(2);
    }
}