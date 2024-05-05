public class Solution
{
    public int MissingInteger(int[] nums)
    {
        var prev = nums[0] - 1;
        var psum = nums.TakeWhile(num => prev + 1 == (prev = num)).Sum();

        Array.Sort(nums);
        while (Array.BinarySearch(nums, psum) >= 0)
            psum += 1;

        return psum;
    }
}