public class Solution
{
    public int MinOperations(int[] nums, int sum)
    {
        var minOps = new int[sum + 1];
        Array.Fill(minOps, int.MaxValue);
        minOps[sum] = 0;
        var reachableValues = Array.ConvertAll(nums, GetReachableValues);

        for (var i = 0; i < nums.Length; i++)
        {
            for (var remain = 1; remain <= sum; remain++)
            {
                if (minOps[remain] != int.MaxValue)
                {
                    foreach (var (val, cost) in reachableValues[i])
                    {
                        if (remain - val >= 0 &&
                            minOps[remain - val] > minOps[remain] + cost)
                            minOps[remain - val] = minOps[remain] + cost;
                    }
                }
            }
        }

        return minOps[0] == int.MaxValue ? -1 : minOps[0];

        // reachable value -> minimum needed operations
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