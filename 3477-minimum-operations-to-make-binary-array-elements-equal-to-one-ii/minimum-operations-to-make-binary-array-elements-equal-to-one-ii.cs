public class Solution
{
    public int MinOperations(int[] nums)
    {
        var flips = 0;

        foreach (var num in nums)
            flips += num ^ ~flips & 1;

        return flips;
    }
}