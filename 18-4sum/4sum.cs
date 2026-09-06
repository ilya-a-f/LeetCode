public class Solution
{
    public IList<IList<int>> FourSum(int[] nums, int target)
    {
        Array.Sort(nums);
        var n = nums.Length;
        var result = new HashSet<(int a, int b, int c, int d)>();

        for (var a =     0; a < n; a++)
        for (var b = a + 1; b < n; b++)
        for (var c = b + 1; c < n; c++)
        for (var d = c + 1; d < n; d++)
        {
            if (1L * nums[a] + nums[b] + nums[c] + nums[d] == target)
                result.Add((nums[a], nums[b], nums[c], nums[d]));
        }

        return result.Select(i => new[] { i.a, i.b, i.c, i.d }).ToList<IList<int>>();
    }
}