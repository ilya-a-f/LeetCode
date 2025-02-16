public class Solution
{
    public int LargestUniqueNumber(int[] nums)
    {
        var value = 0;
        var count = 0;
        Array.Sort(nums);
        Array.Reverse(nums);

        for (var i = 0; i < nums.Length; i++)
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