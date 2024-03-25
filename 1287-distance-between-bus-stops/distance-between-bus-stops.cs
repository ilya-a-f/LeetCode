public class Solution
{
    public int DistanceBetweenBusStops(int[] distance, int start, int destination)
    {
        var a = Math.Min(start, destination);
        var b = Math.Max(start, destination);

        return Enumerable.Range(0, distance.Length)
            .GroupBy(i => a <= i && i < b, i => distance[i])
            .Min(g => g.Sum());
    }
}