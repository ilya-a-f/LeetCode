public class Solution
{
    public int DistanceBetweenBusStops(int[] distance, int start, int destination)
    {
        int sum1 = 0, i1 = start;
        while (i1 != destination)
        {
            sum1 += distance[i1];            
            i1 = (i1 + 1) % distance.Length;
        }

        var sum2 = distance.Sum() - sum1;
        return Math.Min(sum1, sum2);
    }
}