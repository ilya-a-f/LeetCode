public class Solution
{
    const int MaxNum = 100;

    public int CountSpecialIntegers(int[] nums)
    {
        var result = 0;
        var prev = int.MinValue;
        Span<int> freq = stackalloc int[MaxNum + 1];

        foreach (var num in nums)
        {
            if (prev == num)
                continue;

            result += freq[prev = num]++ switch
            {
                0 => +1,
                1 => -1,
                _ =>  0,
            };
        }

        return result;
    }
}