public class Solution
{
    public int[] PivotArray(int[] nums, int pivot)
    {
        MergeBottomUp(num => num < pivot);
        MergeBottomUp(num => num <= pivot);
        return nums;

        void MergeBottomUp(Predicate<int> predicate)
        {
            for (var size = 2; size < nums.Length; size *= 2)
            {
                for (var beg = 0; beg < nums.Length; beg += size)
                {
                    var end = Math.Min(beg + size, nums.Length);
                    var span = nums.AsSpan(beg..end);
                    StablePartition(span, predicate);
                }
            }

            StablePartition(nums, predicate);
        }

        void StablePartition(Span<int> span, Predicate<int> predicate)
        {
            var index = 0;
            var left = SkipWhileTrue(span, ref index);
            var mid = SkipWhileFalse(span, ref index);
            var right = SkipWhileTrue(span, ref index);

            mid = left + right - mid;
            span[left..right].Reverse();
            span[mid..right].Reverse();
            span[left..mid].Reverse();

            int SkipWhileFalse(Span<int> span, ref int index)
            {
                for (; index < span.Length; index++)
                    if (predicate(span[index]))
                        return index;

                return span.Length;
            }

            int SkipWhileTrue(Span<int> span, ref int index)
            {
                for (; index < span.Length; index++)
                    if (!predicate(span[index]))
                        return index;

                return span.Length;
            }
        }
    }
}