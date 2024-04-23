public class Solution
{
    public int[] AnswerQueries(int[] nums, int[] queries)
    {
        var sum = 0;
        Array.Sort(nums);
        var sums = Array.ConvertAll(nums, num => sum += num);
        var result = Array.ConvertAll(queries, q => BinarySearch(sums, q));
        return result;
    }

    public int BinarySearch(int[] sums, int query)
    {
        var left = 0;
        var right = sums.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (query < sums[mid])
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}