public class Solution
{
    public IList<long> MinOperations(int[] nums, int[] queries)
    {
        Array.Sort(nums);

        var sum = 0L;
        var prefix = Array.ConvertAll(nums, num => sum += num);

        return Array.ConvertAll(queries, query =>
        {
            var index = UpperBound(nums, query);
            var ops = prefix[^1] + query * ( 2L * index - nums.Length);

            if (index - 1 >= 0)
                ops -= 2L * prefix[index - 1];

            return ops;
        });
    }

    public int UpperBound(int[] arr, long target)
    {
        var left = 0;
        var right = arr.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (arr[mid] >= target)
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}