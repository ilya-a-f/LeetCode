public class Solution
{
    public int FindDuplicate(int[] nums)
    {
        var result = int.MinValue;

        foreach (var num in nums.Select(Math.Abs))
        {
            if (int.IsPositive(nums[num - 1]))
                nums[num - 1] *= -1;
            else
                return num;
        }

        return int.MinValue;
    }
}