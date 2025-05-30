public class Solution
{
    public int ClosestMeetingNode(int[] edges, int node1, int node2)
    {
        var dict1 = new Dictionary<int, int>(edges.Length);
        var dict2 = new Dictionary<int, int>(edges.Length);

        while (node1 != -1 && dict1.TryAdd(node1, dict1.Count))
            node1 = edges[node1];

        while (node2 != -1 && dict2.TryAdd(node2, dict2.Count))
            node2 = edges[node2];

        var result = (dist: int.MaxValue, node: -1);

        for (var i = 0; i < edges.Length; i++)
        {
            if (!dict1.TryGetValue(i, out var dist1) ||
                !dict2.TryGetValue(i, out var dist2))
                continue;

            var dist = Math.Max(dist1, dist2);
            if ((dist, i).CompareTo(result) < 0)
                result = (dist, i);
        }

        return result.node;
    }
}