public class Solution
{
    public long MaximumImportance(int n, int[][] roads)
    {
        var cities = new int[n];

        foreach (var road in roads)
        {
            ++cities[road[0]];
            ++cities[road[1]];
        }

        return cities.Order()
            .Zip(Enumerable.Range(1, n))
            .Sum(p => 1L * p.First * p.Second);
    }
}