public class Solution
{
    public int LargestUniqueNumber(int[] nums)
    {
        Array.Sort(nums);
        var value = 0;
        var count = 0;

        for (var i = nums.Length - 1; i >= 0; i--)
        {
            if (nums[i] == value)
                count++;
            else if (count == 1)
                break;
            else
                (value, count) = (nums[i], 1);
        }

        return count == 1 ? value : -1;
    }
}