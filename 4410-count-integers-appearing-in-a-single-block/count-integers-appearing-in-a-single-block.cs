using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public int CountSpecialIntegers(int[] nums)
    {
        var result = 0;
        var dict = new Dictionary<int, int>();

        for (var i = 0; i < nums.Length; i++)
        {
            ref var freq = ref GetValueRefOrAddDefault(
                dict, nums[i], out var _);

            if (i == 0 || nums[i] != nums[i - 1])
            {
                freq++;
                result += freq == 1 ? 1 : 0;
                result -= freq == 2 ? 1 : 0;
            }
        }

        return result;
    }
}