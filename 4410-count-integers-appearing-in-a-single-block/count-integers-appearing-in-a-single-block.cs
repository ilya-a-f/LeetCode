public class Solution
{
    const int MaxNum = 100;

    public int CountSpecialIntegers(int[] nums)
    {
        var result = 0;
        Span<int> freq = stackalloc int[MaxNum + 1];

        for (var i = 0; i < nums.Length; i++)
        {
            if (i == 0 || nums[i] != nums[i - 1])
            {
                result += ++freq[nums[i]] switch
                {
                    1 => +1,
                    2 => -1,
                    _ => 0,
                };
            }
        }

        return result;
    }
}