public class Solution
{
    public int RemoveDuplicates(int[] nums)
    {
        var length = 0;

        foreach (var num in nums)
        {
            if (length < 2 || nums[length - 2] != num)
                nums[length++] = num;
        }

        return length;
    }
}