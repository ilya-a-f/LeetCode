public class Solution
{
    public int MaximumLength(int[] nums)
    {
        var odd = 0;
        var even = 0;
        var alternating = 0;
        var prevIsOdd = null as bool?;

        foreach (var num in nums)
        {
            if (int.IsOddInteger(num))
                odd += 1;
            
            if (int.IsEvenInteger(num))
                even += 1;

            if (int.IsOddInteger(num) != prevIsOdd)
            {
                prevIsOdd = int.IsOddInteger(num);
                alternating += 1;
            }
        }

        return new[] { odd, even, alternating }.Max();
    }
}