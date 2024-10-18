public class Solution
{
    public int CountMaxOrSubsets(int[] nums)
    {
        var result = 0;
        var maximum = nums.Aggregate((a, n) => a | n);

        for (int i = 0; i < 1 << nums.Length; i++)
        {
            var or = 0;

            for (int j = 0; j < nums.Length; j++)
                if ((i & 1 << j) != 0)
                    or |= nums[j];

            if (or == maximum)
                result += 1;
        }

        return result;
    }
}