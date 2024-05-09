public class Solution
{
    public bool ValidPath(int n, int[][] edges, int source, int destination)
    {
        var edgeDict = new Dictionary<int, List<int>>();
        foreach (var edge in edges)
        {
            var u = edge[0];
            var v = edge[1];
            edgeDict.TryAdd(u, new List<int>());
            edgeDict.TryAdd(v, new List<int>());
            edgeDict[u].Add(v);
            edgeDict[v].Add(u);
        }

        var queue = new Queue<int>([source]);
        var visited = new HashSet<int>([source]);

        while (queue.Any())
        {
            var current = queue.Dequeue();
            Console.WriteLine(current);
            if (current == destination)
                return true;
            
            if (!edgeDict.ContainsKey(current))
                continue;

            foreach (var next in edgeDict[current])
                if (visited.Add(next))
                    queue.Enqueue(next);
        }

        return false;
    }
}