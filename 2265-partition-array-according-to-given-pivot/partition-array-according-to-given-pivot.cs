public class Solution
{
    public int[] PivotArray(int[] nums, int pivot)
    {
        // Pre-count elements < pivot to locate the [>= pivot] suffix boundary after Phase 1
        var countLess = 0;
        foreach (var x in nums)
            if (x < pivot) countLess++;

        // Phase 1: O(n log n), O(1) — stably partition [< pivot | >= pivot]
        BottomUpMerge(nums, pivot);

        // Phase 2: O(n), O(1) — compact pivot-equals to front of the [>= pivot] suffix
        // Exploits that all = pivot elements are identical: only > pivot order must be preserved
        CompactPivotsToFront(((Span<int>)nums)[countLess..], pivot);

        return nums;
    }

    void BottomUpMerge(Span<int> span, int pivot)
    {
        // Single pass (LessThanPivot only); PivotComparison enum removed as it's no longer needed
        for (var size = 2; size < span.Length; size *= 2)
        {
            for (var start = 0; start < span.Length; start += size)
            {
                var end = Math.Min(start + size, span.Length);
                RotationMerge(span[start..end], pivot);
            }
        }

        RotationMerge(span, pivot);
    }

    void RotationMerge(Span<int> span, int pivot)
    {
        var left = Find(span, pivot, 0, expected: false);
        if (left == span.Length) return;

        var mid = Find(span, pivot, left + 1, expected: true);
        if (mid == span.Length) return;

        var right = Find(span, pivot, mid + 1, expected: false);
        var rotationMid = left + right - mid;

        span[left..right].Reverse();
        span[left..rotationMid].Reverse();
        span[rotationMid..right].Reverse();
    }

    int Find(Span<int> span, int pivot, int from, bool expected)
    {
        // Comparison hardcoded to (x < pivot); switch expression removed with the enum
        for (var index = from; index < span.Length; index++)
        {
            if ((span[index] < pivot) == expected)
                return index;
        }

        return span.Length;
    }

    // Right-to-left pass: shifts > pivot elements rightward preserving relative order,
    // then backfills the vacated prefix with pivot — O(n) time, O(1) space
    void CompactPivotsToFront(Span<int> span, int pivot)
    {
        var write = span.Length - 1;
        for (var read = span.Length - 1; read >= 0; read--)
        {
            if (span[read] != pivot)
                span[write--] = span[read]; // Shift > pivot element right, order is preserved
        }

        span[..(write + 1)].Fill(pivot); // Backfill remaining prefix with pivot value
    }
}