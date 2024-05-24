public class Solution
{
    public int FindLengthOfShortestSubarray(int[] arr)
    {
        var prefix = GetIncreasingPrefixLength(arr);
        var suffix = GetIncreasingSuffixLength(arr);

        var left = 0;
        var right = arr.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (CanRemoveSubarray(length: mid))
                right = mid;
            else
                left = mid + 1;
        }

        return left;

        bool CanRemoveSubarray(int length)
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
    }

    public int GetIncreasingPrefixLength(int[] arr)
    {
        for (var i = 1; i < arr.Length; i++)
            if (arr[i - 1] > arr[i])
                return i;

        return arr.Length;
    }

    public int GetIncreasingSuffixLength(int[] arr)
    {
        for (var i = 1; i < arr.Length; i++)
            if (arr[^(i + 1)] > arr[^i])
                return i;

        return arr.Length;
    }
}