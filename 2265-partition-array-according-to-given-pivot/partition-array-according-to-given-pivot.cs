public class Solution
{
    enum Comparison { LessThenPivot, LessOrEqualPivot };

    public int[] PivotArray(int[] nums, int pivot)
    {
        BottomUpMerge(Comparison.LessThenPivot);
        BottomUpMerge(Comparison.LessOrEqualPivot);
        return nums;

        void BottomUpMerge(Comparison comparison)
        {
            for (var size = 2; size < nums.Length; size *= 2)
            for (var beg = 0; beg < nums.Length; beg += size)
            {
                var end = Math.Min(beg + size, nums.Length);
                var span = nums.AsSpan(beg..end);
                RotationMerge(comparison, span);
            }

            RotationMerge(comparison, nums);
        }

        void RotationMerge(Comparison comparison, Span<int> span)
        {
            var left = SkipWhileTrue(comparison, span, 0);
            var mid = SkipWhileFalse(comparison, span, left + 1);
            var right = SkipWhileTrue(comparison, span, mid + 1);

            mid = left + right - mid;
            span[left..right].Reverse();
            span[mid..right].Reverse();
            span[left..mid].Reverse();
        }

        int SkipWhileTrue(Comparison comparison, Span<int> span, int start)
        {
            for (var index = start; index < span.Length; index++)
            {
                var condition = comparison switch
                {
                    Comparison.LessThenPivot => span[index] < pivot,
                    Comparison.LessOrEqualPivot => span[index] <= pivot,
                };

                if (!condition)
                    return index;
            }

            return span.Length;
        }

        int SkipWhileFalse(Comparison comparison, Span<int> span, int start)
        {
            for (var index = start; index < span.Length; index++)
            {
                var condition = comparison switch
                {
                    Comparison.LessThenPivot => span[index] < pivot,
                    Comparison.LessOrEqualPivot => span[index] <= pivot,
                };

                if (condition)
                    return index;
            }

            return span.Length;
        }
    }
}