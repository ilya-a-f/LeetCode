public class Solution
{
    enum PivotComparison { LessThanPivot, LessOrEqualPivot };

    public int[] PivotArray(int[] nums, int pivot)
    {
        BottomUpMerge(PivotComparison.LessThanPivot);
        BottomUpMerge(PivotComparison.LessOrEqualPivot);
        return nums;

        void BottomUpMerge(PivotComparison comparison)
        {
            for (var size = 2; size < nums.Length; size *= 2)
            for (var start = 0; start < nums.Length; start += size)
            {
                var end = Math.Min(start + size, nums.Length);
                var window = nums.AsSpan(start..end);
                RotationMerge(comparison, window);
            }

            RotationMerge(comparison, nums);
        }

        void RotationMerge(PivotComparison comparison, Span<int> span)
        {
            var left = Find(expected: false, comparison, span, 0);
            var mid = Find(expected: true, comparison, span, left + 1);
            var right = Find(expected: false, comparison, span, mid + 1);
            var rotationMid = left + right - mid;

            span[left..right].Reverse();
            span[rotationMid..right].Reverse();
            span[left..rotationMid].Reverse();
        }

        int Find(bool expected, PivotComparison comparison, Span<int> span, int from)
        {
            for (var index = from; index < span.Length; index++)
            {
                var result = comparison switch
                {
                    PivotComparison.LessThanPivot => span[index] < pivot,
                    PivotComparison.LessOrEqualPivot => span[index] <= pivot,
                };

                if (result == expected)
                    return index;
            }

            return span.Length;
        }
    }
}