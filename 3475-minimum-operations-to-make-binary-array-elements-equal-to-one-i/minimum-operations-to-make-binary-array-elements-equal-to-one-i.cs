public class Solution
{
    public int MinOperations(ReadOnlySpan<int> nums)
    {
        var result = 0;
        var flipNext = 0;
        var flipNextNext = 0;

        foreach (var num in nums)
        {
            var flipCurr = flipNext ^ num ^ 1;
            flipNext = flipNextNext ^ flipCurr;
            flipNextNext = flipCurr;
            result += flipCurr;
        }

        if (flipNextNext != 0 ||
            flipNext != 0)
            return -1;

        return result;
    }
}