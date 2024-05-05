public class Solution
{
    public int MissingInteger(int[] nums)
    {
        var sum = nums[0];
        var prev = nums[0];

        foreach (var num in nums.Skip(1))
        {
            if (prev + 1 == (prev = num))
                sum += num;
            else
                break;
        }

        var index = 0;
        Array.Sort(nums);
        while ((index = Array.BinarySearch(nums, sum)) >= 0)
            sum += 1;

        return sum;
    }
}