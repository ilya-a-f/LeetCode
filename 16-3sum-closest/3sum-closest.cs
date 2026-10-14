public class Solution
{
    public int ThreeSumClosest(int[] nums, int target)
    {
        Array.Sort(nums);

        var result = int.MaxValue;

        for (var i = 0; i < nums.Length; i++)
        {
            if (i == 0 || nums[i - 1] != nums[i])
                TwoSum(nums[i], nums.AsSpan(i + 1));
        }

        return result;

        void TwoSum(int num, ReadOnlySpan<int> span)
        {
            var left = 0;
            var right = span.Length - 1;

            while (left < right)
            {
                var sum = num + span[left] + span[right];

                if (result == int.MaxValue ||
                    Math.Abs(sum - target) < Math.Abs(result - target))
                    result = sum;

                if (sum < target)
                {
                    left += 1;
                    continue;
                }

                if (sum > target)
                {
                    right -= 1;
                    continue;
                }

                left++;
                right--;
            }
        }
    }
}