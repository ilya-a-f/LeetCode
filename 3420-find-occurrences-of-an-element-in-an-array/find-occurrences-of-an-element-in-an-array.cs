public class Solution
{
    public int[] OccurrencesOfElement(int[] nums, int[] queries, int x)
    {
        var indexes = Enumerable.Range(0, nums.Length)
            .Where(i => nums[i] == x)
            .ToList();

        return Array.ConvertAll(queries, query =>
            query <= indexes.Count ? indexes[query - 1] : -1);
    }
}