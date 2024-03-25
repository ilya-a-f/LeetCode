public class Solution
{
    public int DistanceBetweenBusStops(int[] distance, int start, int destination) =>
        Enumerable.Range(0, distance.Length)
            .GroupBy(i =>
                Math.Min(start, destination) <= i &&
                Math.Max(start, destination) >  i,
                (_, g) => g.Sum(i => distance[i]))
            .Min();
}