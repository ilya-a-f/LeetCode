public class Solution
{
    public long MaxTotal(int[] nums, string s)
    {
        var op0 = 0L;
        var op1 = long.MinValue;

        for (var i = nums.Length - 1; i >= 0; i--)
        {
            if (s[i] == '0')
            {
                if (op1 != long.MinValue)
                {
                    op0 = Math.Max(op0, nums[i] + op1);
                    op1 = long.MinValue;
                }
            }

            if (s[i] == '1')
            {
                if (op1 != long.MinValue)
                {
                    op1 = Math.Max(op0, nums[i] + op1);
                    op0 = op0 + nums[i];
                }
                else
                {
                    op1 = op0;
                    op0 += nums[i];
                }
            }

            //Console.WriteLine($"i={i} op0={op0} op1={op1}");
        }
        
        return op0;
    }
}