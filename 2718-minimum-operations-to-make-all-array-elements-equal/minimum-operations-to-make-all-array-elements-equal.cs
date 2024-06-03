public class Solution
{
    public IList<long> MinOperations(int[] nums, int[] queries)
    {
        Array.Sort(nums);

        var sum = 0L;
        var prefix = Array.ConvertAll(nums, num => sum += num);

        //Console.WriteLine(string.Join(", ", nums));
        //Console.WriteLine(string.Join(", ", prefix));

        return Array.ConvertAll(queries, query =>
        {
            var ops = 0L;
            var index = BinarySearch(nums, num => num > query);
            //Console.WriteLine($"q={query} index={index}");

            if (index - 1 >= 0)
                ops += 1L * query * index - prefix[index - 1];

            ops += prefix[^1] - (index > 0 ? prefix[index - 1] : 0) - 1L * query * (nums.Length - index);

            return ops;
        });
    }

    public int BinarySearch(int[] arr, Predicate<int> predicate)
    {
        var left = 0;
        var right = arr.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (predicate(arr[mid]))
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}