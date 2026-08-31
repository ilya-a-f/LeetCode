public class Solution
{
    public int MinOperations(int[] nums, int sum)
    {
        var minOps = new int[sum + 1];
        Array.Fill(minOps, int.MaxValue);
        minOps[sum] = 0;

        // Cache GetOperations results per distinct value of `num` (num <= 500) to avoid recomputation on duplicates
        var cache = new Dictionary<int, KeyValuePair<int, int>[]>();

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
            var visited = new bool[sum + 1];               // O(1) existence check instead of SortedList's O(n) shift-on-insert
            var list = new List<KeyValuePair<int, int>>();

            for (var ops = 0; num > 0; num /= 2, ops++)
                TryAddMultiplications(num, ops);

            list.Sort((a, b) => a.Key.CompareTo(b.Key));    // single O(m log m) sort replaces per-insert O(m) shifting
            return list.ToArray();

            void TryAddMultiplications(int num, int ops)
            {
                while (num <= sum && !visited[num])
                {
                    visited[num] = true;
                    list.Add(new KeyValuePair<int, int>(num, ops));
                    num *= 2;
                    ops += 1;
                }
            }
        }
    } 
}