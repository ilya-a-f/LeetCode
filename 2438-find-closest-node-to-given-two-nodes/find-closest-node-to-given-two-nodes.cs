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

        var result = -1;
        var maxDist = int.MaxValue;

        for (var i = 0; i < edges.Length; i++)
        {
            if (!dict1.ContainsKey(i) || !dict2.ContainsKey(i))
                continue;
            
            var dist = Math.Max(dict1[i], dict2[i]);
            if (dist < maxDist || dist == maxDist && i < result)
            {
                result = i;
                maxDist = dist;
            }
        }

        return result;
    }
}