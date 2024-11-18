public class Solution
{
    public int[] ProductExceptSelf(int[] nums)
    {
        var result = new int[nums.Length];

        for (int i = 0, prod = 1; i < nums.Length; i++)
        {
            result[i] = prod;
            prod *= nums[i];            
        }

        for (int i = nums.Length - 1, prod = 1; i >= 0; i--)
        {
            result[i] *= prod;
            prod *= nums[i];
        }

        return result;
    }
}