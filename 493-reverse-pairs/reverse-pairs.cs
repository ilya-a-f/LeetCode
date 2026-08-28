public class Solution
{
    public int ReversePairs(Span<int> nums)
    {
        if (nums.Length <= 1)
            return 0;

        Span<int> buffer = stackalloc int[nums.Length]; // single shared scratch buffer allocated once for the whole run
        return ReversePairs(nums, buffer);
    }

    int ReversePairs(Span<int> nums, Span<int> buffer)
    {
        if (nums.Length <= 1)
            return 0;

        var result = 0;
        var mid = nums.Length / 2;
        var left = nums[..mid];
        var right = nums[mid..];
        result += ReversePairs(left);
        result += ReversePairs(right);
        result += CountPairs(left, right);
        MergeSortedHalfs(nums, left, right);
        return result;
    }

    int CountPairs(Span<int> left, Span<int> right)
    {
        var pairs = 0;

        for (int i = 0, j = 0; i < left.Length; i++)
        {
            while (j < right.Length && left[i] > 2L * right[j])
                j++;

            pairs += j;
        }

        return pairs;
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