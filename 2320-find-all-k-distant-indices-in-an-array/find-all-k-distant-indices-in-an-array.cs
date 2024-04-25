public class Solution
{
    public IList<int> FindKDistantIndices(int[] nums, int key, int k)
    {
        var result = new List<int>();
        var j = 0;

        for (var i = 0; i < nums.Length; i++)
            if (nums[i] == key)
                for (j = Math.Max(j, i - k); j <= Math.Min(nums.Length - 1, i + k); j++)
                    result.Add(j);

        return result;
    }

}