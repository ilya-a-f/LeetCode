public class Solution
{
    public long MaximumImportance(int n, int[][] roads)
    {
        var cities = roads.Aggregate(new int[n], (cities, road) =>
        {
            ++cities[road[0]];
            ++cities[road[1]];
            return cities;
        });

        return cities.Order()
            .Zip(Enumerable.Range(1, n))
            .Sum(p => 1L * p.First * p.Second);
    }
}