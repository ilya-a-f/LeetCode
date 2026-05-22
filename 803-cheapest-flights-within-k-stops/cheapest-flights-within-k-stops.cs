public class Solution
{
    public int FindCheapestPrice(int n, int[][] flights, int src, int dst, int k)
    {
        var queue = new PriorityQueue<(int City, int Stops), int>();
        var adj = BuildAdjacencyArr();
        var costs = new int[n][];

        for (var i = 0; i < n; i++)
        {
            costs[i] = new int[k + 2];
            Array.Fill(costs[i], int.MaxValue);
        }

        queue.Enqueue((src, k + 1), 0);
        costs[src][k + 1] = 0;

        while (queue.TryDequeue(out var curr, out var currCost))
        {
            var (currCity, stopsLeft) = curr;

            if (currCity == dst)
                return currCost;

            if (costs[currCity][stopsLeft] < currCost)
                continue;

            if (--stopsLeft < 0)
                continue;
            
            foreach (var (nextCity, price) in adj[currCity])
            {
                var nextCost = currCost + price;

                if (costs[nextCity][stopsLeft] > nextCost)
                {
                    costs[nextCity][stopsLeft] = nextCost;
                    queue.Enqueue((nextCity, stopsLeft), nextCost);
                }
            }
        }

        return -1;

        List<(int, int)>[] BuildAdjacencyArr()
        {
            var arr = new List<(int, int)>[n];

            for (var i = 0; i < n; i++)
                arr[i] = new();

            foreach (var flight in flights)
            {
                var from  = flight[0];
                var to    = flight[1];
                var price = flight[2];
                arr[from].Add((to, price));
            }

            return arr;
        }
    }
}