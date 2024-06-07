public class Solution
{
    public int FindPairs(int[] nums, int k)
    {
        Array.Sort(nums);

        var result = 0;

        for (var i = 0; i < nums.Length; i++)
        {
            if (i == 0 || nums[i] != nums[i - 1])
            {
                var sindex = i + 1;
                var length = nums.Length - i - 1;
                var target = nums[i] + k;

                if (Array.BinarySearch(nums, sindex, length, target) >= 0)
                    result += 1;
            }
        }

        return result;
    }
}