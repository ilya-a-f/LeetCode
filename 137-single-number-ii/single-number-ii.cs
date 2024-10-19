public class Solution
{
    public int SingleNumber(int[] nums)
    {
        int one = 0, two = 0;

        foreach (var num in nums)
        {
            one = num & ~one & ~two | ~num & one;
            two = num & ~one & ~two | ~num & two;
        }

        return one;
    }
}