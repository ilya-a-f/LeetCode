public class Solution
{
    public int FindDuplicate(int[] nums)
    {
        foreach (var num in nums.Select(Math.Abs))
        {
            nums[num - 1] *= -1;

            if (int.IsPositive(nums[num - 1]))
            {
                for (var i = 0; i < nums.Length; i++)
                    if (int.IsNegative(nums[i]))
                        nums[i] *= -1;

                return num;
            }
        }

        throw new Exception("Invalid input");
    }
}