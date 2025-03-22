public class Solution
{
    public int MaximumGap(int[] nums)
    {
        nums.RadixSort(0, nums.Length);

        var result = 0;
        for (var i = 1; i < nums.Length; i++)
            result = Math.Max(result, nums[i] - nums[i - 1]);

        return result;
    }
}

public static class Extensions
{
    public static void RadixSort(this int[] arr, int start, int end, int bitMask = int.MinValue)
    {
        System.Diagnostics.Debug.Assert(start <= end);
        System.Diagnostics.Debug.Assert(bitMask != 0);

        var index = end;
        for (var i = start; i < index;)
        {
            if ((arr[i] & bitMask) != 0)
                (arr[i], arr[--index]) = (arr[index], arr[i]);
            else
                i++;
        }

        if (start != index && bitMask != 1)
            arr.RadixSort(start, index, bitMask >>> 1);

        if (index != end && bitMask != 1)
            arr.RadixSort(index, end, bitMask >>> 1);
    }
}