public class Solution
{
    public int MinOperations(int[] nums)
    {
        var flip1 = 0;
        var flip2 = 0;
        var result = 0;

        foreach (var num in nums)
        {
            var flip0 = flip1 ^ num ^ 1;
            flip1 = flip2 ^ flip0;
            result += flip2 = flip0;
        }

        return flip1 + flip2 == 0 ? result : -1;
    }
}