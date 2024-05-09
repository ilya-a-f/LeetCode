public class Solution {
    public bool ValidPath(int n, int[][] edges, int source, int destination) {
        var dict = new Dictionary<int, List<int>>();
        foreach (var edge in edges) {
            var u = edge[0];
            var v = edge[1];
            if (!dict.ContainsKey(u)) {
                dict[u] = new List<int>();
            }
            if (!dict.ContainsKey(v)) {
                dict[v] = new List<int>();
            }
            dict[u].Add(v);
            dict[v].Add(u);
        }
        var visited = new HashSet<int>();
        var queue = new Queue<int>();
        queue.Enqueue(source);
        while (queue.Count > 0) {
            var current = queue.Dequeue();
            visited.Add(current);
            if (current == destination) {
                return true;
            }
            foreach (var i in dict[current]) {
                if (!visited.Contains(i)){
                    queue.Enqueue(i);
                    visited.Add(i);
                }
            }
        }
        return false;
    }
}