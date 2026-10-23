public class Solution
{
    public int SortPermutation(int[] nums)
    {
        var result = int.MaxValue;

        for (var i = 0; i < nums.Length; i++)
        {
            if (nums[i] != i)
                result &= nums[i];
        }

        return result != int.MaxValue ? result : 0;
    }
}