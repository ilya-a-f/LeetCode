public class Solution
{
    public long MaxTotal(int[] nums, string s)
    {
        var op0 = 0L;
        var op1 = 0L;
        var pendingToken = false;

        for (var i = nums.Length - 1; i >= 0; i--)
        {
            if (s[i] == '0')
            {
                op0 = pendingToken ? Math.Max(op0, op1 + nums[i]) : op0;
                pendingToken = false;
                op1 = 0L;
            }

            if (s[i] == '1')
            {
                op1 = pendingToken ? Math.Max(op0, nums[i] + op1) : op0;
                pendingToken = true;
                op0 = op0 + nums[i];
            }
        }

        return op0;
    }
}