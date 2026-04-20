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
            foreach (var child in nestedInteger.GetList())
                Dfs(child, depth + 1);

            var integer = nestedInteger.GetInteger();
            maxDepth = Math.Max(depth, maxDepth);
            sumIntDepth += integer * (depth - 1);
            sumInt += integer;
            return;
        }
    }
}