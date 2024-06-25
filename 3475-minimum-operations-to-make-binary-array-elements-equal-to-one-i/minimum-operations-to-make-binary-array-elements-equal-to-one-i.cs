public class Solution
{
    public int MinOperations(int[] nums)
    {
        var pre = 0;
        var prepre = 0;

        var result = nums.Sum(num =>
        {
            var flip = num ^ pre ^ prepre ^ 1;
            prepre = pre;
            pre = flip;
            return flip;
        });

        return pre + prepre == 0 ? result : -1;
    }
}