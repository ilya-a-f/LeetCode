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
                var span = nums.AsSpan(start..end);
                RotationMerge(comparison, span);
            }

            RotationMerge(comparison, nums);
        }

        void RotationMerge(PivotComparison comparison, Span<int> span)
        {
            var left = Skip(whileResultIs: true, comparison, span, from: 0);
            var mid = Skip(whileResultIs: false, comparison, span, from: left + 1);
            var right = Skip(whileResultIs: true, comparison, span, from: mid + 1);
            var rotationIndex = left + right - mid;

            span[left..right].Reverse();
            span[rotationIndex..right].Reverse();
            span[left..rotationIndex].Reverse();
        }

        int Skip(bool whileResultIs, PivotComparison comparison, Span<int> span, int from)
        {
            for (var index = from; index < span.Length; index++)
            {
                var comparisonResult = comparison switch
                {
                    PivotComparison.LessThanPivot => span[index] < pivot,
                    PivotComparison.LessOrEqualPivot => span[index] <= pivot,
                };

                if (comparisonResult != whileResultIs)
                    return index;
            }

            return span.Length;
        }
    }
}