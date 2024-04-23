public class Solution
{
    public int[] AnswerQueries(int[] nums, int[] queries)
    {
        Array.Sort(nums);

        var sum = 0;
        foreach (ref var num in nums.AsSpan())
            num = sum += num;

        return Array.ConvertAll(queries, query =>
        {
            var n = Array.BinarySearch(nums, query + 1);
            return n >= 0 ? n : ~n;
        });
    }
}