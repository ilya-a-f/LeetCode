public class Solution
{
    public int FindPairs(int[] nums, int k)
    {
        Array.Sort(nums);

        var result = 0;
        var prev = int.MinValue;

        for (var i = 0; i < nums.Length; i++)
        {
            if (prev == (prev = nums[i]))
                continue;

            var target = nums[i] + k;
            var j = Array.BinarySearch(nums, i + 1, nums.Length - i - 1, target);
            result += j >= 0 ? 1 : 0;
        }

        return result;
    }
}