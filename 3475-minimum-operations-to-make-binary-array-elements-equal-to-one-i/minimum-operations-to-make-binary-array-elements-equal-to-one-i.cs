public class Solution
{
    public int MinOperations(int[] nums)
    {
        var result = 0;
        var flip0 = 0;
        var flip1 = 0;
        var flip2 = 0;

        foreach (var num in nums)
        {
            result += flip0 = flip1 ^ num ^ 1;
            flip1 = flip2 ^ flip0;
            flip2 = flip0;
        }

        return flip0 + flip1 + flip2 == 0 ? result : -1;
    }
}