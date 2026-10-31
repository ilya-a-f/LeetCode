public class Solution
{
    public int MaxSumAfterPartitioning(int[] arr, int k)
    {
        var n = arr.Length;
        var cache = new int[n];
        Array.Fill(cache, int.MinValue);
        return MaxSum(0);

        int MaxSum(int index)
        {
            if (index == n)
                return 0;

            if (cache[index] != int.MinValue)
                return cache[index];

            var max = 0;

            for (var i = index; i < index + k && i < n; i++)
            {
                max = Math.Max(max, arr[i]);
                var sum = MaxSum(i + 1);
                sum += (i - index + 1) * max;
                cache[index] = Math.Max(cache[index], sum);
            }

            return cache[index];
        }
    }
}