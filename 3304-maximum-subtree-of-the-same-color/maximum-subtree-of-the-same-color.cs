public class Solution
{
    public int MaximumSubtreeSize(int[][] edges, int[] colors)
    {
        var result = 0;
        var n = edges.Length + 1;
        var subtreeSize = new int[n];
        var subtreeSame = new bool[n];
        var children = edges.ToLookup(e => e[0], e => e[1]);

        for (var i = n - 1; i >= 0; i--)
        {
            subtreeSize[i] = 1;
            subtreeSame[i] = true;

            foreach (var c in children[i])
            {
                subtreeSize[i] += subtreeSize[c];
                subtreeSame[i] &= subtreeSame[c];
                subtreeSame[i] &= colors[i] == colors[c];
            }

            if (subtreeSame[i])
                result = Math.Max(result, subtreeSize[i]);
        }

        return result;
    }
}