public class Solution
{
    public int FirstUniqueEven(int[] nums)
    {
        var exactlyOnce = Int128.Zero;
        var atLeastOnce = Int128.Zero;

        foreach (var num in nums)
        {
            var mask = Int128.One << num;
            if ((mask & atLeastOnce) != 0)
                exactlyOnce &= ~mask;
            else
                exactlyOnce |= mask;

            atLeastOnce |= mask;
        }

        foreach (var num in nums)
        {
            if ((exactlyOnce & (Int128.One << num)) != 0
                && int.IsEvenInteger(num))
                return num;
        }

        return -1;
    }
}