public class Solution
{
    public int[] AnswerQueries(int[] nums, int[] queries)
    {
        Array.Sort(nums);

        var sum = 0;
        var sums = Array.ConvertAll(nums, num => sum += num);
        return Array.ConvertAll(queries, q => FindAnswer(sums, q));
    }

    public int FindAnswer(int[] sums, int query)
    {
        var left = 0;
        var right = sums.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (sums[mid] > query)
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}