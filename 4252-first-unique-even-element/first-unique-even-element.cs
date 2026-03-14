public class Solution
{
    public int FirstUniqueEven(int[] nums)
    {
        var once = Int128.Zero;
        var many = Int128.Zero;

        foreach (var num in nums)
        {
            var mask = Int128.One << num;
            if ((mask & once) == 0 &&
                (mask & many) == 0)
                once |= mask;
            else
                once &= ~mask;

            many |= mask;
        }

        foreach (var num in nums)
        {
            if ((once & (Int128.One << num)) != 0
                && int.IsEvenInteger(num))
                return num;
        }

        return -1;
    }
}