public class Solution
{
    enum PivotComparison { LessThanPivot, LessOrEqualPivot }

    public int[] PivotArray(int[] nums, int pivot)
    {
        BottomUpMerge(nums, pivot, PivotComparison.LessThanPivot);
        BottomUpMerge(nums, pivot, PivotComparison.LessOrEqualPivot);
        return nums;
    }

    void BottomUpMerge(Span<int> span, int pivot, PivotComparison comparison)
    {
        for (var size = 2; size < span.Length; size *= 2)
        {
            for (var start = 0; start < span.Length; start += size)
            {
                var end = Math.Min(start + size, span.Length);
                RotationMerge(span[start..end], pivot, comparison);
            }
        }

        RotationMerge(span, pivot, comparison);
    }

    void RotationMerge(Span<int> span, int pivot, PivotComparison comparison)
    {
        var left = Find(span, pivot, comparison, 0, expected: false);
        if (left == span.Length) return;

        var mid = Find(span, pivot, comparison, left + 1, expected: true);
        if (mid == span.Length) return;

        var right = Find(span, pivot, comparison, mid + 1, expected: false);
        var rotationMid = left + right - mid;

        span[left..right].Reverse();
        span[left..rotationMid].Reverse();
        span[rotationMid..right].Reverse();
    }

    int Find(Span<int> span, int pivot, PivotComparison comparison, int from, bool expected)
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