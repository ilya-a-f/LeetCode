public class Solution
{
    public int[] FindIndices(int[] nums, int indexDifference, int valueDifference)
    {
        var values = new SortedSet<int>();
        var indices = new Dictionary<int, int>();

        for (int i = indexDifference, j = 0; i < nums.Length; i++, j++)
        {
            values.Add(nums[j]);
            indices.TryAdd(nums[j], j);

            if (Math.Abs(values.Min - nums[i]) >= valueDifference)
                return [i, indices[values.Min]];

            if (Math.Abs(values.Max - nums[i]) >= valueDifference)
                return [i, indices[values.Max]];
        }

        return [-1, -1];
    }
}