using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public int CountSpecialIntegers(int[] nums)
    {
        var dict = new Dictionary<int, bool>();
        var prev = null as int?;
        var result = 0;

        foreach (var num in nums)
        {
            ref var isSpecial = ref GetValueRefOrAddDefault(
                dict, num, out var exists);

            if (prev != (prev = num) && isSpecial)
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