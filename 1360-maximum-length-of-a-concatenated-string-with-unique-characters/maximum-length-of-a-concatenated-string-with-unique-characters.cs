public class Solution
{
    public int MaxLength(IList<string> arr)
    {
        var n = arr.Count;
        var totalStates = 1 << n;
        var (dpChrs, dpLens) = InitDpState();

/*
        for (var i = 0; i < totalStates; i++)
        {
            var state = Convert.ToString(i, 2).PadLeft(n, '0');
            var chars = Convert.ToString(dpChrs[i], 2).PadLeft('z' - 'a' + 1, '0');
            Console.WriteLine($"i={i} {state} len={dpLens[i]} chars={chars}");
        }
        */

        for (var mask = 1; mask < totalStates; mask++)
        for (var tmp = mask; tmp > 0; tmp = tmp & (tmp - 1))
        {
            var currMask = tmp & -tmp;
            var prevMask = mask ^ currMask;

            if ((dpChrs[prevMask] & dpChrs[currMask]) == 0)
            {
                if (dpLens[mask] < dpLens[prevMask] + dpLens[currMask])
                {
                    dpLens[mask] = dpLens[prevMask] + dpLens[currMask];
                    dpChrs[mask] = dpChrs[prevMask] | dpChrs[currMask];
                }
            }
        }

        return dpLens.Max();

        (int[], int[]) InitDpState()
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