public class Solution
{
    public int DepthSumInverse(IList<NestedInteger> nestedList)
    {
        var sumInt = 0;
        var maxDepth = 0;
        var sumIntDepth = 0;

        foreach (var nestedInteger in nestedList)
            Dfs(nestedInteger, depth: 1);

        return maxDepth * sumInt - sumIntDepth;

        void Dfs(NestedInteger nestedInteger, int depth)
        {
            if (nestedInteger.IsInteger())
            {
                maxDepth = Math.Max(depth + 1, maxDepth);

                var integer = nestedInteger.GetInteger();
                sumIntDepth += integer * depth;
                sumInt += integer;
                return;
            }

            foreach (var child in nestedInteger.GetList() ?? [])
                Dfs(child, depth + 1);
        }
    }
}