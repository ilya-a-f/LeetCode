public class Solution
{
    public int MinOperations(int[] nums, int sum)
    {
        var minOps = new int[sum + 1];
        Array.Fill(minOps, int.MaxValue);
        var cache = new Dictionary<int, KeyValuePair<int, int>[]>();
        minOps[sum] = 0;

        foreach (var num in nums)
        {
            if (!cache.TryGetValue(num, out var operations))
            {
                operations = GetOperations(num);
                cache[num] = operations; // reuse for repeated values in nums
            }

            for (var s = 1; s <= sum; s++)
            {
                if (minOps[s] == int.MaxValue) continue;

                foreach (var (val, ops) in operations)
                {
                    if (s < val) break;

                    if (minOps[s - val] > minOps[s] + ops)
                        minOps[s - val] = minOps[s] + ops;
                }
            }
        }

        return minOps[0] == int.MaxValue ? -1 : minOps[0];

        // pairs of (reachable value, minimum operations)
        // sorted ascending by 'reachable value'
        KeyValuePair<int, int>[] GetOperations(int num)
        {
            var list = new SortedList<int, int>();

            for (var ops = 0; num > 0; num /= 2, ops++)
                TryAddMultiplications(num, ops);

            return list.ToArray();

            void TryAddMultiplications(int num, int ops)
            {
                while (num <= sum && list.TryAdd(num, ops))
                {
                    num *= 2;
                    ops += 1;
                }
            }
        }
    } 
}