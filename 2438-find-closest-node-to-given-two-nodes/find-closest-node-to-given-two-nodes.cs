public class Solution
{
    public int ClosestMeetingNode(int[] edges, int node1, int node2)
    {
        var dist1 = GetDistances(node1);
        var dist2 = GetDistances(node2);
        var result = (dist: int.MaxValue, node: -1);

        for (var i = 0; i < edges.Length; i++)
        {
            var dist = Math.Max(dist1[i], dist2[i]);

            if (dist < result.dist || dist == result.dist && i < result.node)
                result = (dist, i);
        }

        return result.node;

        int[] GetDistances(int node)
        {
            var dist = new int[edges.Length];
            Array.Fill(dist, int.MaxValue);
            var distance = 0;

            while (node != -1 && dist[node] == int.MaxValue)
            {
                dist[node] = distance;
                node = edges[node];
                distance += 1;
            }
            
            return dist;
        }
    }
}