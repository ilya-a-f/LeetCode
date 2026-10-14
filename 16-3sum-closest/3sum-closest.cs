public class Solution
{
    public int ThreeSumClosest(int[] nums, int target)
    {
        Array.Sort(nums);
        var diff = int.MaxValue;

        for (var i = 0; i < nums.Length; i++)
            TwoSum(nums[i], nums.AsSpan(i + 1));

        return target + diff;

        void TwoSum(int num, ReadOnlySpan<int> span)
        {
            var left = 0;
            var right = span.Length - 1;

            while (left < right)
            {
                var sum = num + span[left] + span[right];

                if (Math.Abs(sum - target) < Math.Abs(diff))
                    diff = sum - target;

                if (sum == target)
                    return;
                else if (sum > target)
                    right--;
                else if (sum < target)
                    left++;
            }
        }
    }
}