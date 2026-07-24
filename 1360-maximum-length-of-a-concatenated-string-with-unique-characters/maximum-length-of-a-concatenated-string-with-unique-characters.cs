public class Solution
{
    public int MaxLength(IList<string> arr)
    {
        var result = 0;
        var (chrs, lens) = InitializeDP(arr);

        for (var mask = 1; mask < chrs.Count; mask++)
        {
            var curr = mask & -mask; // rightmost set bit
            var prev = mask ^ curr; // unset rightmost bit

            if ((chrs[prev] & chrs[curr]) != 0)
                continue;

            if (lens[mask] < lens[prev] + lens[curr])
            {
                lens[mask] = lens[prev] + lens[curr];
                chrs[mask] = chrs[prev] | chrs[curr];
            }

            result = Math.Max(result, lens[mask]);
        }

        return result;
    }

    (IList<int> chrs, IList<int> lens) InitializeDP(IList<string> arr)
    {
        var chrs = new List<int>();
        var lens = new List<int>();

        for (var i = 0; i < arr.Count; i++)
        {
            var chars = 0;
            var valid = true;

            foreach (var c in arr[i])
            {
                valid = (chars & 1 << c) == 0;
                if (valid)
                    chars |= 1 << c;
                else
                    break;
            }

            if (valid)
            {
                chrs.Add(chars);
                lens.Add(arr[i].Length);
            }
        }

        var dpChrs = new int[1 << chrs.Count];
        var dpLens = new int[1 << lens.Count];

        for (var i = 0; i < chrs.Count; i++)
        {
            dpChrs[1 << i] = chrs[i];
            dpLens[1 << i] = lens[i];
        }

        return (dpChrs, dpLens);
    }
}