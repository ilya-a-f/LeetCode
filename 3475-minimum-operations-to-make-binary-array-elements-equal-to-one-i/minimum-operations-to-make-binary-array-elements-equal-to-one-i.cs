public class Solution
{
    public int MinOperations(int[] nums)
    {
        var result = 0;
        var flipNext = 0;
        var flipNextNext = 0;

        foreach (var num in nums)
        {
            var flipCurr = flipNext ^ num ^ 1;
            flipNext = flipNextNext ^ flipCurr;
            result += flipNextNext = flipCurr;
        }

        if (flipNext + flipNextNext != 0)
            return -1;

        return result;
    }
}