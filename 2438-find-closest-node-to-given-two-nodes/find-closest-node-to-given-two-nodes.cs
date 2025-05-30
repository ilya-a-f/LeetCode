public class Solution
{
    public int ClosestMeetingNode(int[] edges, int node1, int node2)
    {
        var dict1 = GetDistances(node1);
        var dict2 = GetDistances(node2);

        var result = (dist: int.MaxValue, node: -1);

        for (var i = 0; i < edges.Length; i++)
        {
            var dist = Math.Max(dict1[i], dict2[i]);
            if ((dist, i).CompareTo(result) < 0)
                result = (dist, i);
        }

        return result.node;

        int[] GetDistances(int node)
        {
            var dict = new int[edges.Length];
            Array.Fill(dict, int.MaxValue);
            var distance = 0;

            while (node != -1 && dict[node] == int.MaxValue)
            {
                dict[node] = distance;
                node = edges[node];
                distance += 1;
            }
            
            return dict;
        }
    }
}