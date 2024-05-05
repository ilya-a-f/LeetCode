public class Solution
{
    public int MissingInteger(int[] nums)
    {
        var prev = nums[0] - 1;
        var sum = nums.TakeWhile(num => prev + 1 == (prev = num)).Sum();

        Array.Sort(nums);
        while (Array.BinarySearch(nums, sum) >= 0)
            sum += 1;

        return sum;
    }
}