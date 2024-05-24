public class Solution
{
    public int FindLengthOfShortestSubarray(int[] arr)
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

        var left = 0;
        var right = arr.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            if (TryRemoveLength(mid))
                right = mid;
            else
                left = mid + 1;
        }

        return left;

        bool TryRemoveLength(int len)
        {
            var first = len;
            var last = arr.Length - len - 1;

            if (prefix[last] || suffix[first])
                return true;

            for (var i = 0; i < last; i++)
            {
                var end = i;
                var beg = i + len + 1;

                if ((prefix[end] && suffix[beg] && arr[end] <= arr[beg]))
                    return true;
            }

            return false;
        }
    }
}