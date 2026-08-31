public class Solution
{
    public int MinOperations(int[] nums, int sum)
    {
        var curr = new int[sum + 1];
        var next = new int[sum + 1];
        var operations = Array.ConvertAll(nums, GetOperations);

        Array.Fill(curr, int.MaxValue);
        curr[sum] = 0;

        for (var i = 0; i < nums.Length; i++)
        {
            for (var r = 0; r <= sum; r++)
            {
                next[r] = curr[r];

                if (curr[r] == int.MaxValue)
                    continue;

                foreach (var (x, cost) in operations[i])
                {
                    if (r >= x)
                        next[r - x] = Math.Min(next[r - x], curr[r] + cost);
                }
            }

            (curr, next) = (next, curr);
        }

        return curr[0] != int.MaxValue ? curr[0] : -1;

        KeyValuePair<int, int>[] GetOperations(int num)
        {
            var dict = new Dictionary<int, int>();
            TryAddMultiplications(num, 0);

            for (int x = num, ops = 0; x > 0; x /= 2, ops++)
                TryAddMultiplications(x, ops);

            return dict.ToArray();

            void TryAddMultiplications(int num, int ops)
            {
                while (0 < num && num <= sum && dict.TryAdd(num, ops))
                {
                    num *= 2;
                    ops += 1;
                }
            }
        }
    } 
}