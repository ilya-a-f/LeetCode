public class Solution
{
    public int DepthSumInverse(IList<NestedInteger> nestedList)
    {
        var sumInt = 0;
        var maxDepth = 0;
        var sumDepths = 0;

        foreach (var nestedInteger in nestedList)
            Dfs(nestedInteger, depth: 1);
        
        return maxDepth * sumInt - sumDepths;

        void Dfs(NestedInteger nestedInteger, int depth)
        {
            if (nestedInteger.IsInteger())
            {
                var integer = nestedInteger.GetInteger();
                maxDepth = Math.Max(depth, maxDepth);
                sumDepths += integer * (depth - 1);
                sumInt += integer;
                return;
            }

            foreach (var child in nestedInteger.GetList())
                Dfs(child, depth + 1);
        }
    }
}