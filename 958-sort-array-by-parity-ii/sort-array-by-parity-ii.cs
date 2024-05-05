public class Solution
{
    public int[] SortArrayByParityII(int[] nums)
    {
        var even = 0;
        var odd = 1;

        while (even < nums.Length && odd < nums.Length)
        {
            if (nums[even] % 2 == 0)
            {
                even += 2;
                continue;
            }

            if (nums[odd] % 2 == 1)
            {
                odd += 2;
                continue;
            }

            (nums[even], nums[odd]) = (nums[odd], nums[even]);
        }

        return nums;
    }
}