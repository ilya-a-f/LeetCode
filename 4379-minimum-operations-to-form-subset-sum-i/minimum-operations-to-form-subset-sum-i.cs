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
        List<(int Val, int Ops)> GetReachableValues(int num)
        {
            var values = new List<(int, int)>();
            values.Add((num, 0));

            for (int x = num * 2, ops = 1; x <= sum; x *= 2, ops++)
                values.Add((x, ops));

            for (int x = num / 2, ops = 1; x >= 1  ; x /= 2, ops++)
                values.Add((x, ops));

            return values;
        }
    }
}