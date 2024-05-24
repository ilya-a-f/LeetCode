public class Solution
{
    public int FindLengthOfShortestSubarray(int[] arr)
    {
        var prefix = GetPrefixLength();
        var suffix = GetSuffixLength();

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
            if (length + suffix >= arr.Length ||
                length + prefix >= arr.Length)
                return true;

            for (int i = 0; i < prefix; i++)
            {
                var j = i + length + 1;

                if (j < arr.Length - suffix)
                    continue;

                if (arr[i] <= arr[j])
                    return true;
            }

            return false;
        }

        int GetPrefixLength()
        {
            for (var i = 1; i < arr.Length; i++)
                if (arr[i - 1] > arr[i])
                    return i;

            return arr.Length;
        }

        int GetSuffixLength()
        {    
            for (var i = 1; i < arr.Length; i++)
                if (arr[^(i + 1)] > arr[^i])
                    return i;

            return arr.Length;
        }
    }
}