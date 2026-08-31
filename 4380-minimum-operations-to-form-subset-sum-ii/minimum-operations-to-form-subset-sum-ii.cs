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

                foreach (var (val, ops) in reachableValues)
                {
                    if (remain - val < 0) continue;

                    if (minOps[remain - val] > minOps[remain] + ops)
                        minOps[remain - val] = minOps[remain] + ops;
                }
            }
        }

        return minOps[0] == int.MaxValue ? -1 : minOps[0];

        // reachable value -> minimum needed operations
        KeyValuePair<int, int>[] GetReachableValues(int x)
        {
            var values = new Dictionary<int, int>();

            for (var ops = 0; x > 0; x /= 2, ops++)
                AddMultiplicationChain(x, ops);

            return values.ToArray();

            void AddMultiplicationChain(int x, int ops)
            {
                while (x <= sum && values.TryAdd(x, ops))
                {
                    x *= 2;
                    ops++;
                }
            }
        }
    } 
}