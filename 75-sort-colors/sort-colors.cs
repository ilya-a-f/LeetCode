public class Solution
{
    public void SortColors(int[] nums)
    {
        Span<int> colors = stackalloc int[3];

        foreach (var num in nums)
            colors[num]++;

        nums.AsSpan(0, colors[0]).Fill(0);
        nums.AsSpan(colors[0], colors[1]).Fill(1);
        nums.AsSpan(colors[0] + colors[1]).Fill(2);
    }
}