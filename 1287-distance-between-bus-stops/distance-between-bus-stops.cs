public class Solution
{
    public int DistanceBetweenBusStops(int[] distance, int start, int destination)
    {
        var a = Math.Min(start, destination);
        var b = Math.Max(start, destination);
        var s = distance[a..b].Sum();
        return Math.Min(s, distance.Sum() - s);
    }
}