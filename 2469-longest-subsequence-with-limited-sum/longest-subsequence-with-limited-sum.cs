public class Solution
{
    public int[] AnswerQueries(int[] nums, int[] queries)
    {
        Array.Sort(nums);

        var s = 0;
        var prefixsums = Array.ConvertAll(nums, n => s += n);

        return Array.ConvertAll(queries, q =>
        {
            var i = Array.BinarySearch(prefixsums, q + 1);
            return i >= 0 ? i : ~i;
        });
    }
}