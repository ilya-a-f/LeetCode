public class Solution
{
    public int MinOperations(int[] nums, int sum)
    {
        var minOps = new int[sum + 1];
        Array.Fill(minOps, int.MaxValue);
        minOps[sum] = 0;

        foreach (var num in nums)
        {
            var operations = GetOperations(num);

            for (var r = 0; r <= sum; r++)
            {
                if (minOps[r] != int.MaxValue)
                {
                    foreach (var (x, ops) in operations)
                    {
                        if (r >= x &&
                            minOps[r - x] > minOps[r] + ops)
                            minOps[r - x] = minOps[r] + ops;
                    }
                }
            }
        }

        return minOps[0] != int.MaxValue ? minOps[0] : -1;

        KeyValuePair<int, int>[] GetOperations(int num)
        {
            var dict = new Dictionary<int, int>();
            TryAddMultiplications(num, ops: 0);

            for (var ops = 0; num > 0; num /= 2, ops++)
                TryAddMultiplications(num, ops);

            return dict.ToArray();

            void TryAddMultiplications(int num, int ops)
            {
                while (num <= sum && dict.TryAdd(num, ops))
                {
                    num *= 2;
                    ops += 1;
                }
            }
        }
    } 
}