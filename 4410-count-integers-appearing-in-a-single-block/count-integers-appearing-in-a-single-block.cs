public class Solution
{
    public int CountSpecialIntegers(int[] nums)
    {
        var dict = new Dictionary<int, bool>();
        dict.Add(nums[0], true);

        for (var i = 1; i < nums.Length; i++)
        {
            if (dict.TryAdd(nums[i], true))
                continue;
            
            if (nums[i] != nums[i - 1])
                dict[nums[i]] = false;
        }

        return dict.Values.Count(t => t);
    }
}