public class Solution
{
    public int ThreeSumClosest(int[] nums, int target)
    {
        Array.Sort(nums);

        var res = nums[0] + nums[1] + nums[2];

        for (var i = 0; i < nums.Length; i++)
        {
            if (i == 0 || nums[i - 1] != nums[i])
                TwoSum(nums[i], nums.AsSpan(i + 1));
        }

        return res;

        void TwoSum(int num, ReadOnlySpan<int> span)
        {
            var left = 0;
            var right = span.Length - 1;

            while (left < right)
            {
                var sum = num + span[left] + span[right];

                if (Math.Abs(sum - target) < Math.Abs(res - target))
                    res = sum;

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