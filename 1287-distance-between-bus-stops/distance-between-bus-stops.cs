public class Solution
{
    public int DistanceBetweenBusStops(int[] distance, int start, int destination)
    {
        var a = Math.Min(start, destination);
        var b = Math.Max(start, destination);
        var sum = 0;
        foreach (var d in distance.AsSpan(a..b))
            sum += d;

        return Math.Min(sum, distance.Sum() - sum);
    }
}