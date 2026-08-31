public class Solution
{
    public int MinOperations(int[] nums, int sum)
    {
        var n = nums.Length;
        var cache = new int[nums.Length + 1, sum + 1];
        var options = Array.ConvertAll(nums, GetOptions);

        for (var s = 0; s <= sum; s++)
            cache[0, s] = int.MaxValue;

        cache[0, sum] = 0;

        for (var i = 0; i < n; i++)
        for (var r = 0; r <= sum; r++)
        {
            cache[i + 1, r] = cache[i, r];

            if (cache[i, r] == int.MaxValue)
                continue;

            foreach (var (x, ops) in options[i])
            {
                if (r - x < 0)
                    continue;

                ref var next = ref cache[i + 1, r - x];
                next = Math.Min(next, cache[i, r] + ops);
            }
        }

        var result = int.MaxValue;

        for (var i = 0; i <= n; i++)
            result = Math.Min(result, cache[i, 0]);

        return result != int.MaxValue ? result : -1;

        List<(int Next, int Ops)> GetOptions(int num)
        {
            var options = new List<(int Next, int Ops)>();

            for (int x = num, ops = 0; x <= sum; x *= 2, ops++)
                options.Add((x, ops));

            for (int x = num / 2, ops = 1; x > 0; x /= 2, ops++)
                options.Add((x, ops));

            return options;
        }
    }
}