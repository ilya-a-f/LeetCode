public class Solution
{
    public int RemoveDuplicates(int[] nums)
    {
        var count = 0;

        foreach (var num in nums)
        {
            if (count < 2 ||
                nums[count - 1] != num ||
                nums[count - 2] != num)
                nums[count++] = num;
        }

        return count;
    }
}