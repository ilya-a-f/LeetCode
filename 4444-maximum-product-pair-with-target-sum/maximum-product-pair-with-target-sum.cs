public class Solution
{
    public int[] MaxProductPair(int[] nums, int target)
    {
        int[] result = [-1, -1];
        int product = int.MinValue;

        for (var i = 0; i < nums.Length; i++)
        for (var j = 0; j < nums.Length; j++)
        {
            if (i != j &&
                IsValid(i, j) &&
                product < nums[i] * nums[j])
            {
                product = nums[i] * nums[j];
                result = [i, j];
            }
        }

        return result;

        bool IsValid(int i, int j) =>
            nums[i] + nums[j] == target &&
            nums[i] > nums[j];
    }
}