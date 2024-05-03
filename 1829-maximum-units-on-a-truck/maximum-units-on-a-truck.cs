public class Solution
{
    public int MaximumUnits(int[][] boxTypes, int truckSize)
    {
        var comparer = Comparer<int>.Create((a, b) => b - a);
        var queue = new PriorityQueue<int, int>(comparer);
        queue.EnqueueRange(boxTypes.Select(bt => (bt[0], bt[1])));
        var result = 0;

        while (truckSize > 0 && queue.TryDequeue(out var boxes, out var units))
        {
            var load = Math.Min(truckSize, boxes);
            result += load * units;
            truckSize -= load;
        }

        return result;
    }
}