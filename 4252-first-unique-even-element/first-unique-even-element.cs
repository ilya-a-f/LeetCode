public class Solution
{
    public int FirstUniqueEven(int[] nums)
    {
        var atleastOnce = Int128.Zero;
        var twiceOrMore = Int128.Zero;

        foreach (var num in nums)
        {
            var mask = Int128.One << num;
            twiceOrMore |= mask & atleastOnce;
            atleastOnce |= mask;
        }

        foreach (var num in nums)
        {
            var mask = Int128.One << num;
            if ((mask & twiceOrMore) == 0 &&
                int.IsEvenInteger(num))
                return num;
        }

        return -1;
    }
}