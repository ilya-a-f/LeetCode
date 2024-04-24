public class Solution
{
    public int[] AnswerQueries(int[] nums, int[] queries)
    {
        var sum = 0;
        var sums = nums.Order().Select(num => sum += num).ToList();
        return queries.Select(q => Math.Abs(sums.BinarySearch(q) + 1)).ToArray();
    }
}