public class Solution
{
    public int MinOperations(int[] nums)
    {
        var result = 0;
        var next1 = 0;
        var next2 = 0;

        foreach (var num in nums)
        {
            var flip = next1 ^ next2 ^ num ^ 1;
            result += flip;
            (next1, next2) = (next2, flip);
        }


        return next1 + next2 == 0 ? result : -1;
    }
}