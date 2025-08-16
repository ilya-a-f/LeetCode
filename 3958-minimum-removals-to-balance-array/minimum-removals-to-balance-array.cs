public class Solution
{
    public int MinRemoval(int[] nums, int k)
    {
        Array.Sort(nums);

        var result = int.MaxValue;

        for (int beg = 0, end = 0; end < nums.Length; end++)
        {
            while (1L * nums[beg] * k < nums[end] && beg < end)
                beg += 1;
            
            var length = end - beg + 1;
            var removal = nums.Length - length;
            result = Math.Min(result, removal);
        }


        return result;
    }
}