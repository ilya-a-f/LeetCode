public class Solution
{
    public int MinOperations(int[] nums, int sum)
    {
        var n = nums.Length;
        var result = int.MaxValue;
        var curr = new int[sum + 1];
        var next = new int[sum + 1];
        var options = Array.ConvertAll(nums, GetOptions);

        Array.Fill(curr, int.MaxValue);
        curr[sum] = 0;

        for (var i = 0; i < n; i++)
        {
            for (var r = 0; r <= sum; r++)
            {
                next[r] = curr[r];

                if (curr[r] == int.MaxValue)
                    continue;

                foreach (var (x, ops) in options[i])
                {
                    if (r - x < 0)
                        continue;

                    next[r - x] = Math.Min(next[r - x], curr[r] + ops);
                }
            }

            (curr, next) = (next, curr);
        }

        return curr[0] != int.MaxValue ? curr[0] : -1;

        List<(int Next, int Ops)> GetOptions(int num)
        {
            var list = new List<(int Next, int Ops)>();

            for (int x = num, ops = 0; x <= sum; x *= 2, ops++)
                list.Add((x, ops));

            for (int x = num / 2, ops = 1; x > 0; x /= 2, ops++)
                list.Add((x, ops));

            return list;
        }
    }
}