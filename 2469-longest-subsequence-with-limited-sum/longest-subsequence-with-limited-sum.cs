public class Solution
{
    public int[] AnswerQueries(int[] nums, int[] queries)
    {
        Array.Sort(nums);

        var sum = 0;
        var sums = Array.ConvertAll(nums, num => sum += num);

        return Array.ConvertAll(queries, query =>
            Math.Abs(Array.BinarySearch(sums, query) + 1));
    }
}