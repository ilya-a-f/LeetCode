public class Solution
{
    public int FindLengthOfShortestSubarray(int[] arr)
    {
        var prefix = GetPrefixLength(arr);
        var suffix = GetSuffixLength(arr);

        if (prefix == arr.Length)
            return 0;

        var left = arr.Length - prefix - suffix;
        var right = arr.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (TryRemoveSubarray(arr, prefix, suffix, mid))
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }

    public bool TryRemoveSubarray(int[] arr, int prefix, int suffix, int length)
    {
        if (length + suffix >= arr.Length ||
            length + prefix >= arr.Length)
            return true;

        for (var i = 0; i < prefix; i++)
        {
            var j = i + length + 1;

            if (j < arr.Length - suffix)
                continue;

            if (arr[i] <= arr[j])
                return true;
        }

        return false;
    }

    public int GetPrefixLength(int[] arr)
    {
        for (var i = 1; i < arr.Length; i++)
            if (arr[i - 1] > arr[i])
                return i;

        return arr.Length;
    }

    public int GetSuffixLength(int[] arr)
    {
        for (var i = 1; i < arr.Length; i++)
            if (arr[^(i + 1)] > arr[^i])
                return i;

        return arr.Length;
    }
}