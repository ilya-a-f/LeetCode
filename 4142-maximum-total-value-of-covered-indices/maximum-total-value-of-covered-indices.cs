public class Solution
{
    public long MaxTotal(int[] nums, string s)
    {
        var op0 = 0L;
        var op1 = int.MinValue as long?;

        for (var i = nums.Length - 1; i >= 0; i--)
        {
            if (s[i] == '0')
            {
                if (op1.HasValue)
                {
                    op0 = Math.Max(op0, nums[i] + op1.Value);
                    op1 = int.MinValue;
                }
            }

            if (s[i] == '1')
            {
                if (op1.HasValue)
                {
                    op1 = Math.Max(op0, nums[i] + op1.Value);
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