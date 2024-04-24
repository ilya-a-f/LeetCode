public class Solution
{
    public int[] AnswerQueries(int[] nums, int[] queries)
    {
        var s = 0;
        var sums = nums.Order().Select(n => s += n).ToList();
        return queries.Select(FindAnswer).ToArray();

        int FindAnswer(int query)
        {
            var i = sums.BinarySearch(query + 1);
            return i >= 0 ? i : ~i;
        }
    }
}