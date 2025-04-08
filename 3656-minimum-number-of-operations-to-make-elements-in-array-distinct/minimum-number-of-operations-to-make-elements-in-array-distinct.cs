public class Solution
{
    public int MinimumOperations(int[] nums)
    {
        var set = new HashSet<int>();

        for (var i = 1; i <= nums.Length; i++)
        {
            if (!set.Add(nums[^i]))
                break;
        }

        return (nums.Length - set.Count + 2) / 3;
    }
}