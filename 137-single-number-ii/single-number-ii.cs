public class Solution
{
    public int SingleNumber(int[] nums)
    {
        var one = 0;
        var two = 0;

        foreach (var num in nums)
        {
            one = ~num & one | num & ~one & ~two;
            two = ~num & two | num & ~one & ~two;
        }

        return one;
    }
}