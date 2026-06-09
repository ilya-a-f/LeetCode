public class Solution
{
    public int[] PivotArray(int[] nums, int pivot)
    {
        BottomUpMerge(num => num < pivot);
        BottomUpMerge(num => num <= pivot);
        return nums;

        void BottomUpMerge(Predicate<int> predicate)
        {
            for (var size = 2; size < nums.Length; size *= 2)
            for (var beg = 0; beg < nums.Length; beg += size)
            {
                var end = Math.Min(beg + size, nums.Length);
                var span = nums.AsSpan(beg..end);
                RotationMerge(predicate, span);
            }

            RotationMerge(predicate, nums);
        }

        void RotationMerge(Predicate<int> predicate, Span<int> span)
        {
            var left = SkipWhileTrue(predicate, span, 0);
            var mid = SkipWhileFalse(predicate, span, left + 1);
            var right = SkipWhileTrue(predicate, span, mid + 1);

            mid = left + right - mid;
            span[left..right].Reverse();
            span[mid..right].Reverse();
            span[left..mid].Reverse();
        }

        int SkipWhileTrue(Predicate<int> predicate, Span<int> span, int start)
        {
            for (var index = start; index < span.Length; index++)
                if (!predicate(span[index]))
                    return index;

            return span.Length;
        }

        int SkipWhileFalse(Predicate<int> predicate, Span<int> span, int start)
        {
            for (var index = start; index < span.Length; index++)
                if (predicate(span[index]))
                    return index;

            return span.Length;
        }
    }
}