public class Solution
{
    Dictionary<int, List<int>> dict = [];

    public Solution(int[] nums)
    {
        for (var i = 0; i < nums.Length; i++)
        {
            if (!dict.TryGetValue(nums[i], out var indices))
                dict[nums[i]] = indices = new();

            indices.Add(i);
        }
    }

    public int Pick(int target)
    {
        var indices = dict[target];
        var i = Random.Shared.Next(indices.Count);
        return indices[i];
    }
}

/**
 * Your Solution object will be instantiated and called as such:
 * Solution obj = new Solution(nums);
 * int param_1 = obj.Pick(target);
 */