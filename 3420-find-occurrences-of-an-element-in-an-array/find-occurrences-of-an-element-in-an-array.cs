public class Solution
{
    public int[] OccurrencesOfElement(int[] nums, int[] queries, int x)
    {
        var indexes = Enumerable.Range(0, nums.Length)
            .Where(i => nums[i] == x)
            .ToList();

        return queries
            .Select(q => q <= indexes.Count ? indexes[q - 1] : -1)
            .ToArray();
    }
}