public class Solution
{
    public bool CanPartition(int[] nums)
    {
        var sum = nums.Sum();
        var cache = new Dictionary<(int, int), bool>();

        if (int.IsOddInteger(sum))
            return false;

        return CanPartition(nums, sum / 2);

        bool CanPartition(ReadOnlySpan<int> nums, int sum)
        {
            if (sum == 0)
                return true;

            if (sum < 0 || nums.IsEmpty)
                return false;

            if (cache.TryGetValue((sum, nums.Length), out var value))
                return value;

            var skip = CanPartition(nums[1..], sum);
            var take = CanPartition(nums[1..], sum - nums[0]);
            return cache[(sum, nums.Length)] = skip || take;
        }
    }
}