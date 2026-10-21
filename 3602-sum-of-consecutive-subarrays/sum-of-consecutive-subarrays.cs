public class Solution
{
    public int GetSum(int[] nums)
    {
        var result = 0L;

        foreach (var num in nums)
            result = (result - num) % 1_000_000_007;
        
        GetSum(+1);
        GetSum(-1);

        return (int)result;

        void GetSum(int diff)
        {
            long sum = 0;
            long len = 0;

            for (var i = 0; i < nums.Length; i++)
            {
                if (i == 0 || nums[i] - nums[i - 1] == diff)
                {
                    len += 1;
                }
                else
                {
                    len = 1;
                    sum = 0;
                }

                var add = (len * nums[i]) % 1_000_000_007;
                sum = (sum + add) % 1_000_000_007;
                result = (result + sum) % 1_000_000_007;
            }
        }
    }
}