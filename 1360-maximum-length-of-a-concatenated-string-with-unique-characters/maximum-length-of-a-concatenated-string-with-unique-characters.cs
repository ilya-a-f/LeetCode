public class Solution
{
    public int MaxLength(IList<string> arr)
    {
        var maxLength = 0;
        var totalMasks = 1 << arr.Count;
        var lengthSum = new int[totalMasks];
        var charMasks = new int[totalMasks];
        Initialize(arr, lengthSum, charMasks);

        for (var mask = 1; mask < totalMasks; mask++)
        {
            var lowest = mask & -mask; // lowest set bit
            var others = mask ^ lowest; // other set bits

            if ((charMasks[lowest] & charMasks[others]) == 0)
            {
                if (lengthSum[mask] < lengthSum[lowest] + lengthSum[others])
                {
                    lengthSum[mask] = lengthSum[lowest] + lengthSum[others];
                    charMasks[mask] = charMasks[lowest] | charMasks[others];
                }
            }

            maxLength = Math.Max(lengthSum[mask], maxLength);
        }

        return maxLength;
    }

    void Initialize(IList<string> arr, int[] lengthSum, int[] charMasks)
    {
        for (var i = 0; i < arr.Count; i++)
        {
            var charMask = 0;
            var valid = true;

            foreach (var c in arr[i])
            {
                valid = (charMask & 1 << c) == 0;
                if (valid)
                    charMask |= 1 << c;
                else
                    break;
            }

            if (valid)
            {
                lengthSum[1 << i] = arr[i].Length;
                charMasks[1 << i] = charMask;
            }
        }
    }
}