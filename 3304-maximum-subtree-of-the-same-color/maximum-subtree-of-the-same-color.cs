public class Solution
{
    const int Root = 0;

    public int MaximumSubtreeSize(int[][] edges, int[] colors)
    {
        var n = edges.Length;
        var children = edges.ToLookup(e => e[0], e => e[1]);
        var result = 0;
        Dfs(Root);
        return result;

        (int? Color, int Size) Dfs(int node)
        {
            var size = 1;
            var color = colors[node];
            var sameColor = true;

            foreach (var child in children[node])
            {
                var (childColor, childSize) = Dfs(child);
                sameColor &= childColor == color;
                size += childSize;
            }

            if (!sameColor)
                return (null, size);

            result = Math.Max(result, size);
            return (color, size);
        }
    }
}