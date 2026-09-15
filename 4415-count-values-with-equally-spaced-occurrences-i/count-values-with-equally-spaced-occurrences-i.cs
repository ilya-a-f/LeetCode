public class Solution
{
    public int CountSpecialIntegers(int[] nums)
    {
        var dict = new Dictionary<int, List<int>>();

        for (var i = 0; i < nums.Length; i++)
        {
            if (!dict.TryGetValue(nums[i], out var indices))
                dict[nums[i]] = indices = new();

            indices.Add(i);
        }

        var result = 0;

        foreach (var indices in dict.Values)
        {
            if (indices.Count != 3)
                continue;

            if (indices[1] - indices[0] == indices[2] - indices[1])
                result += 1;
        }

        return result;
    }
}