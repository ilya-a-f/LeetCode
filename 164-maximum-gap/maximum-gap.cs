public class Solution
{
    public int MaximumGap(int[] nums)
    {
        var lzc = int.LeadingZeroCount(nums.Max());
        nums.RadixSort(0, nums.Length, sizeof(int) * 8 - lzc);
        var result = 0;

        for (var i = 1; i < nums.Length; i++)
            result = Math.Max(result, nums[i] - nums[i - 1]);

        return result;
    }
}

public static class Extensions
{
    public static void RadixSort(this int[] arr, int start, int end, int n)
    {
        if (start >= end || n < 0)
            return;

        var index = end;

        for (var i = start; i < index;)
        {
            var num = arr[i];
            if ((num & 1 << n) != 0)
            {
                //index -= 1;
                (arr[i], arr[--index]) = (arr[index], arr[i]);
            }
            else
                i++;
        }

        arr.RadixSort(start, index, n - 1);
        arr.RadixSort(index, end, n - 1);
    }
}