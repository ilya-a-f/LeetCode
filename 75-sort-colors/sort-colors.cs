public class Solution
{
    public void SortColors(int[] nums)
    {
        var colors = new int[3];

        for (var i = 0; i < nums.Length; i++)
            colors[nums[i]]++;

        var n = 0;

        foreach (var color in new[] { 0, 1, 2})
        {
            for (var i = n; i < n + colors[color]; i++)
                nums[i] = color;

            n += colors[color];
        }
    }
}