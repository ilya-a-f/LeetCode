public class Solution
{
    public int MaxSumAfterPartitioning(int[] arr, int k)
    {
        var n = arr.Length;
        var cache = new Dictionary<int, int>();
        return MaxSum(0);

        int MaxSum(int index)
        {
            if (index == n)
                return 0;

            if (cache.TryGetValue(index, out var result))
                return result;

            var max = 0;

            for (var i = index; i < index + k && i < n; i++)
            {
                max = Math.Max(max, arr[i]);
                var sum = MaxSum(i + 1);
                sum += (i - index + 1) * max;
                result = Math.Max(result, sum);
            }

            return cache[index] = result;
        }
    }
}