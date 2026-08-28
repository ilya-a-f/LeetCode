public class Solution
{
    public int ReversePairs(int[] nums)
    {
        var result = 0;
        MergeSort(nums);
        return result;

        void MergeSort(Span<int> span)
        {
            var n = span.Length;
            if (n <= 1)
                return;
            
            var mid = n / 2;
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
            if (left.Length == 0 || right.Length == 0)
                return;

            var j = 0;

            for (var i = 0; i < left.Length; i++)
            {
                while (j < right.Length && left[i] > 2L * right[j])
                {
                    j++;
                }

                result += j;
            }
        }
    }
}