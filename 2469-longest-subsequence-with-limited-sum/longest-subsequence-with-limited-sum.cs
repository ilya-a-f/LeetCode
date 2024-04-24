public class Solution
{
    public int[] AnswerQueries(int[] nums, int[] queries)
    {
        var s = 0;
        var ss = nums.Order().Select(n => s += n).ToList();
        return queries.Select(q => Math.Abs(ss.BinarySearch(q) + 1)).ToArray();
    }
}