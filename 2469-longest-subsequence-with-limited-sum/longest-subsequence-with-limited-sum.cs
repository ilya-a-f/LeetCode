public class Solution
{
    public int[] AnswerQueries(int[] nums, int[] queries)
    {
        var sum = 0;
        var sums = nums.Order().Select(num => sum += num).ToArray();
        return Array.ConvertAll(queries, q => FindAnswer(sums, q));
    }

    public int FindAnswer(int[] sums, int query)
    {
        var i = Array.BinarySearch(sums, query + 1);
        return i < 0 ? ~i : i;
    }
}