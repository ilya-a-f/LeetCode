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

        (int Next, int Cost)[] GetOperations(int num)
        {
            var list = new List<(int, int)>();
            AddMultiplications(num, 0);

            for (int x = num, ops = 0; x > 0; x /= 2, ops++)
                list.Add((x, ops));

            for (var i = 0; i < int.Log2(num); i++)
            {
                if (((num >> i) & 1) != 0)
                    AddMultiplications(num >> (i + 1), i + 1);
            }

            return list.ToArray();

            void AddMultiplications(int num, int ops)
            {
                if (num == 0)
                    return;

                ops += 1;

                for (int x = num * 2; x <= sum; x *= 2, ops++)
                    list.Add((x, ops));
            }
        }
    } 
}