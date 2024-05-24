public class Solution
{
    public int FindLengthOfShortestSubarray(int[] arr)
    {
        var (prefix, suffix) = GetAffixes();

        var left = 0;
        var right = arr.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (TryRemoveSubarray(mid))
                right = mid;
            else
                left = mid + 1;
        }

        return left;

        bool TryRemoveSubarray(int length)
        {
            var result = false;
            var first = length;
            var last = arr.Length - length - 1;

            result |= suffix[first] || prefix[last];

            for (var i = 0; !result && i < last; i++)
            {
                var end = i;
                var beg = i + length + 1;
                result |= prefix[end] && suffix[beg] && arr[end] <= arr[beg];
            }

            return result;
        }

        (bool[] prefix, bool[] suffix) GetAffixes()
        {
            var prefix = new bool[arr.Length];
            var suffix = new bool[arr.Length];

            prefix[0] = suffix[^1] = true;

            for (var i = 1; i < arr.Length; i++)
            {
                var j = arr.Length - i - 1;
                prefix[i] = prefix[i - 1] && arr[i] >= arr[i - 1];
                suffix[j] = suffix[j + 1] && arr[j] <= arr[j + 1];
            }

            return (prefix, suffix);
        }
    }
}