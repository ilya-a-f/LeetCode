using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public int CountSpecialIntegers(int[] nums)
    {
        var dict = new Dictionary<int, bool>();
        var result = 0;
        var prev = int.MaxValue;

        foreach (var num in nums)
        {
            ref var isSpecial = ref GetValueRefOrAddDefault(
                dict, num, out var exists);

            if (isSpecial && num != prev)
            {
                isSpecial = false;
                result -= 1;
            }

            if (!exists)
            {
                isSpecial = true;
                result += 1;
            }

            prev = num;
        }

        return result;
    }
}