public class Solution
{
    public int MaxLength(IList<string> arr)
    {
        var result = 0;
        var n = arr.Count;
        var totalStates = 1 << n;
        var (dpChrs, dpLens) = InitializeDpState();

        for (var mask = 1; mask < totalStates; mask++)
        {
            var curr = mask & -mask; // rightmost set bit
            var prev = mask ^ curr; // unset rightmost bit

            if ((dpChrs[prev] & dpChrs[curr]) != 0)
            {
                dpLens[mask] = int.MinValue;
                continue;
            }

            if (dpLens[mask] < dpLens[prev] + dpLens[curr])
            {
                dpLens[mask] = dpLens[prev] + dpLens[curr];
                dpChrs[mask] = dpChrs[prev] | dpChrs[curr];
                result = Math.Max(result, dpLens[mask]);
            }
        }

        return result;

        (int[] Chrs, int[] Lens) InitializeDpState()
        {
            var dpChrs = new int[totalStates];
            var dpLens = new int[totalStates];

            for (var i = 0; i < n; i++)
            {
                var chars = 0;
                var valid = true;

                foreach (var c in arr[i])
                {
                    valid &= (chars & (1 << c)) == 0;
                    if (!valid) break;
                    chars |= 1 << c;
                }

                if (valid)
                {
                    dpChrs[1 << i] = chars;
                    dpLens[1 << i] = arr[i].Length;
                    result = Math.Max(result, arr[i].Length);
                }
            }

            return (dpChrs, dpLens);
        }
    }
}