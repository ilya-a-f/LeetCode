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
            var left = SkipWhile(comparison, span, 0, true);
            var mid = SkipWhile(comparison, span, left + 1, false);
            var right = SkipWhile(comparison, span, mid + 1, true);

            mid = left + right - mid;
            span[left..right].Reverse();
            span[mid..right].Reverse();
            span[left..mid].Reverse();
        }

        int SkipWhile(Comparison comparison, Span<int> span, int start, bool condition)
        {
            for (var index = start; index < span.Length; index++)
            {
                var result = comparison switch
                {
                    Comparison.LessThenPivot => span[index] < pivot,
                    Comparison.LessOrEqualPivot => span[index] <= pivot,
                };

                if (result != condition)
                    return index;
            }

            return span.Length;
        }
    }
}