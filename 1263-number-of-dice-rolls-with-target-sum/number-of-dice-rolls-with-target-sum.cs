public class Solution
{
    public int NumRollsToTarget(int n, int k, int target)
    {
        var cache = new Dictionary<(int, int), int>();
        return Count(0, target);

        int Count(int index, int sum)
        {
            if (index == n - 1)
                return sum >= 1 && sum <= k ? 1 : 0;

            var key = (index, sum);
            if (cache.TryGetValue(key, out var result))
                return result;

            for (var i = 1; i <= k; i++)
            {
                result += Count(index + 1, sum - i);
                result %= 1_000_000_007;
            }

            return cache[key] = result;
        }
    }
}