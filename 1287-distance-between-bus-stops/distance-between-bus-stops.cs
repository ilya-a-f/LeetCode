public class Solution
{
    public int DistanceBetweenBusStops(int[] distance, int start, int destination)
    {
        var a = Math.Min(start, destination);
        var b = Math.Max(start, destination);
        var ars = new ArraySegment<int>(distance, a, b - a);
        var sum = ars.Sum();
        return Math.Min(sum, distance.Sum() - sum);
    }
}