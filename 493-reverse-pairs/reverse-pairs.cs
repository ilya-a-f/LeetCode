public class Solution
{
    public int ReversePairs(int[] nums)
    {
        var result = 0;
        MergeSort(nums);
        return result;

        void MergeSort(Span<int> span)
        {
            if (span.Length == 1)
                return;

            var mid = span.Length / 2;
            var left = span[..mid];
            var right = span[mid..];
            MergeSort(left);
            MergeSort(right);
            CountReversePairs(left, right);
            MergeSorted(span, left, right);
        }

        void MergeSorted(Span<int> span, Span<int> left, Span<int> right)
        {
            var i = 0;
            var j = 0;
            var index = 0;
            var buffer = new int[span.Length];

            while (index < buffer.Length)
            {
                if (i < left.Length && (
                        j == right.Length ||
                        left[i] <= right[j]))
                    buffer[index++] = left[i++];
                else
                    buffer[index++] = right[j++];
            }

            buffer.CopyTo(span);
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
    }
}