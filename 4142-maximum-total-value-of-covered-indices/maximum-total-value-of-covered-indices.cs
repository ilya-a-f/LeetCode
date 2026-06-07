public class Solution
{
    public long MaxTotal(int[] nums, string s)
    {
        var op0 = 0L;
        var op1 = null as long?;

        for (var i = nums.Length - 1; i >= 0; i--)
        {
            if (s[i] == '0')
            {
                op0 = Max(op0, nums[i] + op1);
                op1 = null;
            }

            if (s[i] == '1')
            {
                op1 = Max(op0, nums[i] + op1);
                op0 = op0 + nums[i];
            }
        }

        return op0;

        long Max(long a, long? b) => 
            b == null ? a : Math.Max(a, b.Value);
    }
}