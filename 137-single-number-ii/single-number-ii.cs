public class Solution
{
    public int SingleNumber(int[] nums)
    {
        var one = 0;
        var two = 0;

        foreach (var num in nums)
        {
            var a = ~num & one | num & ~one & ~two;
            var b =  num & one | ~num & two;
            (one, two) = (a, b);
        }

        return one;
    }
}