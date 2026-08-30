public class Solution
{
    public int CountSpecialIntegers(int[] nums)
    {
        var isSpecial = new Dictionary<int, bool>();
        isSpecial[nums[0]] = true;
        var result = 1;

        for (var i = 1; i < nums.Length; i++)
        {
            if (isSpecial.TryAdd(nums[i], true))
            {
                result += 1;
                continue;
            }

            if (nums[i] != nums[i - 1] && isSpecial[nums[i]])
            {
                isSpecial[nums[i]] = false;
                result -= 1;
            }
        }

        return result;
    }
}