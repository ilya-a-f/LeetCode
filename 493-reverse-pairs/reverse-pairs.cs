public class Solution
{
    public int ReversePairs(Span<int> nums)
    {
        int result = 0;
        if (nums.Length <= 1)
            return result;

        var mid = nums.Length / 2;
        var left = nums[..mid];
        var right = nums[mid..];
        result += ReversePairs(left);
        result += ReversePairs(right);
        CountReversePairs(left, right);
        MergeSortedHalfs(nums, left, right);
        return result;

        void CountReversePairs(Span<int> left, Span<int> right)
        {
            for (int i = 0, j = 0; i < left.Length; i++)
            {
                while (j < right.Length && left[i] > 2L * right[j])
                    j++;

                result += j;
            }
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
}