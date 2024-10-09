public class Solution
{
    public int[] NodesBetweenCriticalPoints(ListNode head)
    {
        int index = 0;
        int? prev = null;
        int? indexFirst = null, indexLast = null;
        int? maxDistance = null, minDistance = null;

        for (var node = head; node != null; node = node.next)
        {
            if (IsCriticalPoint(prev, node.val, node.next?.val))
            {
                maxDistance = Max(maxDistance, index - indexFirst);
                minDistance = Min(minDistance, index - indexLast);
                indexFirst ??= index;
                indexLast = index;
            }

            prev = node.val;
            index += 1;
        }

        return [minDistance ?? -1, maxDistance ?? -1];

        bool IsCriticalPoint(int? prev, int? curr, int? next) =>
            curr > prev && curr > next || curr < prev && curr < next;

        int? Max(int? a, int? b) => a is null && b is null ? null :
            Math.Max(a ?? int.MinValue, b ?? int.MinValue);

        int? Min(int? a, int? b) => a is null && b is null ? null :
            Math.Min(a ?? int.MaxValue, b ?? int.MaxValue);
    }
}