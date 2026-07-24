public class Solution
{
    public int MaxLength(IList<string> arr)
    {
        var result = 0;
        var totalMasks = 1 << arr.Count;
        var sumLengths = new int[totalMasks];
        var charStates = new int[totalMasks];
        InitializeStates(arr, sumLengths, charStates);

        for (var mask = 1; mask < totalMasks; mask++)
        {
            var lowest = mask & -mask; // rightmost set bit
            var others = mask ^ lowest; // unset rightmost bit

            if ((charStates[lowest] & charStates[others]) == 0)
            {
                if (sumLengths[mask] < sumLengths[lowest] + sumLengths[others])
                {
                    sumLengths[mask] = sumLengths[lowest] + sumLengths[others];
                    charStates[mask] = charStates[lowest] | charStates[others];
                }
            }

            result = Math.Max(result, sumLengths[mask]);
        }

        return result;
    }

    void InitializeStates(IList<string> arr, int[] sumLengths, int[] charStates)
    {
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
                sumLengths[1 << i] = arr[i].Length;
                charStates[1 << i] = chars;
            }
        }
    }
}