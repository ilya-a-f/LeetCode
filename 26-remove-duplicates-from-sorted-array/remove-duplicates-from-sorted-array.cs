public class Solution
{
    public int RemoveDuplicates(int[] nums)
    {
        var length = 0;

        foreach (var num in nums)
        {
            if (length < 1 || nums[length - 1] != num)
                nums[length++] = num;
        }

        return length;
    }
}