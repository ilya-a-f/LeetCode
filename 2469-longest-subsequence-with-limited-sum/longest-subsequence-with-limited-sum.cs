public class Solution
{
    public int[] AnswerQueries(int[] nums, int[] queries)
    {
        Array.Sort(nums);

        var sum = 0;
        foreach (ref var num in nums.AsSpan())
            num = sum += num;

        foreach (ref var query in queries.AsSpan())
        {
            var n = Array.BinarySearch(nums, query + 1);
            query = n >= 0 ? n : ~n;
        }

        return queries;
    }
}