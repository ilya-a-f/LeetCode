public class Solution
{
    public int MaxLength(IList<string> arr)
    {
        var result = 0;
        var n = arr.Count;
        var totalStates = 1 << n;
        var chrs = new int[totalStates];
        var lens = new int[totalStates];
        InitializeStates(arr, chrs, lens);

        for (var mask = 1; mask < totalStates; mask++)
        {
            var curr = mask & -mask; // rightmost set bit
            var prev = mask ^ curr; // unset rightmost bit

            if ((chrs[prev] & chrs[curr]) == 0)
            {
                if (lens[mask] < lens[prev] + lens[curr])
                {
                    lens[mask] = lens[prev] + lens[curr];
                    chrs[mask] = chrs[prev] | chrs[curr];
                }
            }

            result = Math.Max(result, lens[mask]);
        }

        return result;
    }

    void InitializeStates(IList<string> arr, int[] chrs, int[] lens)
    {
        for (var i = 0; i < arr.Count; i++)
        {
            var chars = 0;
            var valid = true;

            foreach (var c in arr[i])
            {
                valid = (chars & (1 << c)) == 0;
                if (valid)
                    chars |= 1 << c;
                else
                    break;
            }

            if (valid)
            {
                lens[1 << i] = arr[i].Length;
                chrs[1 << i] = chars;
            }
        }
    }
}