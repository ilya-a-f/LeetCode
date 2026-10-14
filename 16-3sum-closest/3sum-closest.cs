public class Solution
{
    public int ThreeSumClosest(int[] nums, int target)
    {
        Array.Sort(nums);
        var diff = int.MaxValue;

        for (var i = 0; i < nums.Length && diff != 0; i++)
            TwoSumClosest(i);

        return target + diff;

        void TwoSumClosest(int i)
        {
            var left = i + 1;
            var right = nums.Length - 1;

            while (left < right)
            {
                var sum = nums[i] + nums[left] + nums[right];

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