public class Solution
{
    public int MaxLength(IList<string> arr)
    {
        var n = arr.Count;
        var totalStates = 1 << n;
        var (dpChrs, dpLens) = InitDpState();

        for (var mask = 1; mask < totalStates; mask++)
        {
            var curr = mask & -mask;
            var prev = mask ^ curr;

            if ((dpChrs[prev] & dpChrs[curr]) != 0)
                continue;

            if (dpLens[mask] < dpLens[prev] + dpLens[curr])
            {
                dpLens[mask] = dpLens[prev] + dpLens[curr];
                dpChrs[mask] = dpChrs[prev] | dpChrs[curr];
            }
        }

        return dpLens.Max();

        (int[] Chrs, int[] Lens) InitDpState()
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
                    chars |= 1 << c;
                }

                if (valid)
                {
                    dpChrs[1 << i] = chars;
                    dpLens[1 << i] = arr[i].Length;
                }
            }

            return (dpChrs, dpLens);
        }
    }
}