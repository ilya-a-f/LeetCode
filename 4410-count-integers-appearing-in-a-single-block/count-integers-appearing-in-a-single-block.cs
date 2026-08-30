public class Solution
{
    const int MaxNum = 100;

    public int CountSpecialIntegers(int[] nums)
    {
        int result = 0, prev = 0;
        Span<int> freq = stackalloc int[MaxNum + 1];

        foreach (var num in nums)
        {
            if (prev != (prev = num))
            {
                result += freq[num]++ switch
                {
                    0 => +1,
                    1 => -1,
                    _ =>  0,
                };
            }
        }

        return result;
    }
}