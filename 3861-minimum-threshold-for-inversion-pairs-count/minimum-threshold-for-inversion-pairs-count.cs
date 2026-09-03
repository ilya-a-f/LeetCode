public class Solution
{
    public int MinThreshold(int[] nums, int k)
    {
        var left = 0;
        var right = int.MaxValue;

        //var treshold = nums.Max() + nums.Min();

        //for (var i = 0; i < treshold; i++)
          //  Console.WriteLine($"i={i} count={CountInversionPairs([..nums], i)}");

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            var count = CountInversionPairs([..nums], mid);

            if (count >= k)
                right = mid;
            else
                left = mid + 1;
        }

        return left != int.MaxValue ? left : -1;
    }

    int CountInversionPairs(Span<int> span, int x)
    {
        if (span.Length <= 1)
            return 0;

        var count = 0;
        var mid = span.Length / 2;
        var left = span[..mid];
        var right = span[mid..];
        count += CountInversionPairs(left, x);
        count += CountInversionPairs(right, x);
  
        for (int i = 0, j = 0, k = 0; i < left.Length; i++)
        {
            while (j < right.Length && left[i] > right[j])
                j++;

            while (k < right.Length && left[i] > right[k] + x)
                k++;
  
            count += j - k;
        }

        MergeSortedHalfs(span, left, right);
        return count;
    }

    void MergeSortedHalfs(Span<int> span, Span<int> left, Span<int> right)
    {
        int i = 0, j = 0, index = 0;
        Span<int> buffer = stackalloc int[span.Length];

        while (i < left.Length && j < right.Length)
        {
            if (left[i] <= right[j])
                buffer[index++] = left[i++];
            else
                buffer[index++] = right[j++];
        }

        while (i < left.Length)
            buffer[index++] = left[i++];

        while (j < right.Length)
            buffer[index++] = right[j++];

        buffer.CopyTo(span);
    }
}