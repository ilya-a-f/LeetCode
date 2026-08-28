public class Solution
{
    public int ReversePairs(int[] nums)
    {
        var result = 0;
        MergeSort(nums);
        return result;

        void MergeSort(Span<int> span)
        {
            if (span.Length <= 1)
                return;

            var mid = span.Length / 2;
            var left = span[..mid];
            var right = span[mid..];
            MergeSort(left);
            MergeSort(right);
            CountReversePairs(left, right);
            MergeSortedHalfs(span, left, right);
        }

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