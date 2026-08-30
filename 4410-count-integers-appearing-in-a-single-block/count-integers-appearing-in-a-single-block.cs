using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public int CountSpecialIntegers(int[] nums)
    {
        var dict = new Dictionary<int, bool>();
        dict[nums[0]] = true;
        var result = 1;

        for (var i = 1; i < nums.Length; i++)
        {
            ref var isSpecial = ref GetValueRefOrAddDefault(
                dict, nums[i], out var exists);

            if (isSpecial && nums[i] != nums[i - 1])
            {
                isSpecial = false;
                result -= 1;
            }

            if (!exists)
            {
                isSpecial = true;
                result += 1;
            }
        }

        return result;
    }
}