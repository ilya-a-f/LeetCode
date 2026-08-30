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
            
            result += !exists ? +1 : 0;
            result += isSpecial && nums[i] != nums[i - 1] ? -1 : 0;
            isSpecial = !exists || (nums[i] == nums[i - 1] && isSpecial);

            // if (!exists)
            // {
            //     isSpecial = true;
            //     result += 1;
            // }
            // else if (nums[i] != nums[i - 1] && isSpecial)
            // {
            //     isSpecial = false;
            //     result -= 1;
            // }
        }

        return result;
    }
}