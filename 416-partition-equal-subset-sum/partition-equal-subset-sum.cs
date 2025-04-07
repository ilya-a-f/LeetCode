public class Solution
{
    Dictionary<(int, int), bool> cache = new();

    public bool CanPartition(int[] nums)
    {
        var sum = nums.Sum();

        if (int.IsOddInteger(sum))
            return false;

        return CanPartition(nums, sum / 2);
    }

    public bool CanPartition(ReadOnlySpan<int> nums, int sum)
    {
        if (sum == 0)
            return true;

        if (sum < 0 || nums.IsEmpty)
            return false;

        if (cache.TryGetValue((sum, nums.Length), out var value))
            return value;

        var take = CanPartition(nums[1..], sum - nums[0]);
        var skip = CanPartition(nums[1..], sum);
        return cache[(sum, nums.Length)] = take || skip;
    }
}