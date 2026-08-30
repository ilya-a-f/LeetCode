public class Solution
{
    public int CountSpecialIntegers(int[] nums)
    {
        var dict = new Dictionary<int, bool>();
        dict.Add(nums[0], true);
        var result = 1;

        for (var i = 1; i < nums.Length; i++)
        {
            if (dict.TryAdd(nums[i], true))
            {
                result += 1;
                continue;
            }

            if (nums[i] != nums[i - 1] && dict[nums[i]])
            {
                dict[nums[i]] = false;
                result -= 1;
            }
        }

        return result;
    }
}