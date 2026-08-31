public class Solution
{
    public int MinOperations(int[] nums, int sum)
    {
        var minOps = new int[sum + 1];
        Array.Fill(minOps, int.MaxValue);
        minOps[sum] = 0;

        foreach (var num in nums)
        {
            var reachableValues = GetReachableValues(num);

            for (var remain = 1; remain <= sum; remain++)
            {
                if (minOps[remain] == int.MaxValue) continue;

                foreach (var (val, cost) in reachableValues)
                {
                    if (remain - val >= 0 &&
                        minOps[remain - val] > minOps[remain] + cost)
                        minOps[remain - val] = minOps[remain] + cost;
                }
            }
        }

        return minOps[0] == int.MaxValue ? -1 : minOps[0];

        // reachable values in ascending order,
        // paired with minimum needed operations
        KeyValuePair<int, int>[] GetReachableValues(int x)
        {
            var dict = new Dictionary<int, int>();

            for (var ops = 0; x > 0; x /= 2, ops++)
                TryAddMultiplications(x, ops);

            return dict.ToArray();

            void TryAddMultiplications(int x, int ops)
            {
                while (x <= sum && dict.TryAdd(x, ops))
                {
                    x *= 2;
                    ops++;
                }
            }
        }
    } 
}