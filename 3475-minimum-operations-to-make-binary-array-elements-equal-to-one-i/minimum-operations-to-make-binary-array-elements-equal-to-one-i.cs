public class Solution
{
    public int MinOperations(int[] nums)
    {
        var pre = 0;
        var prepre = 0;
        var result = 0;

        for (var i = 0; i < nums.Length; i++)
        {
            var flip = nums[i] ^ pre ^ prepre ^ 1;
            result += flip;
            prepre = pre;
            pre = flip;
        }

        return pre + prepre == 0 ? result : -1;
    }
}