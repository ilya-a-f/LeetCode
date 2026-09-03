public class Solution
{
    public int MinThreshold(int[] nums, int k)
    {
        var n = nums.Length;
        var max = nums.Max();
        Span<int> span = stackalloc int[n];
        Span<int> buffer = stackalloc int[n];

        var left = 0;
        var right = max;

        while (left < right)
        {
            nums.CopyTo(span);
            var mid = left + (right - left) / 2;
            var count = CountPairs(span, buffer, mid);

            if (count >= k)
                right = mid;
            else
                left = mid + 1;
        }

        return left != max ? left : -1;
    }

    int CountPairs(Span<int> span, Span<int> buffer, int threshold)
    {
        var count = 0;
        if (span.Length <= 1)
            return count;

        var mid = span.Length / 2;
        var left = span[..mid];
        var right = span[mid..];
        count += CountPairs(left, buffer, threshold);
        count += CountPairs(right, buffer, threshold);
  
        for (int i = 0, j1 = 0, j2 = 0; i < left.Length; i++)
        {
            while (j1 < right.Length && left[i] > right[j1])
                j1++;

            while (j2 < right.Length && left[i] > right[j2] + threshold)
                j2++;
  
            count += j1 - j2;
        }

        MergeSortedHalfs(span, buffer, left, right);
        return count;
    }

    void MergeSortedHalfs(Span<int> span, Span<int> buffer, Span<int> left, Span<int> right)
    {
        int i = 0, j = 0, index = 0;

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

        buffer[..index].CopyTo(span);
    }
}