public class Solution
{
    public int FirstUniqueEven(int[] nums)
    {
        var atleastOnce = 0L;
        var twiceOrMore = 0L;

        foreach (var num in nums)
        {
            if (int.IsEvenInteger(num))
            {
                var mask = 1L << num / 2;
                twiceOrMore |= mask & atleastOnce;
                atleastOnce |= mask;
            }
        }

        foreach (var num in nums)
        {
            if (int.IsEvenInteger(num))
            {
                var mask = 1L << num / 2;
                if ((mask & twiceOrMore) == 0)
                    return num;
            }
        }

        return -1;
    }
}