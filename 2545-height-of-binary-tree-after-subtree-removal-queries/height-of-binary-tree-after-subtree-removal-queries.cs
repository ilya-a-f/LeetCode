public class Solution
{
    public int[] TreeQueries(TreeNode root, int[] queries)
    {
        var depths = new Dictionary<int, int>();
        var maxLeft = 0;
        var maxRight = 0;
        Left2Right(root, depth: 0);
        Right2Left(root, depth: 0);
        return Array.ConvertAll(queries, q => depths[q]);

        void Left2Right(TreeNode node, int depth)
        {
            if (node != null)
            {
                var d = depths.GetValueOrDefault(node.val);
                depths[node.val] = Math.Max(d, maxLeft);
                maxLeft = Math.Max(depth, maxLeft);
                Left2Right(node.left, depth + 1);
                Left2Right(node.right, depth + 1);
            }
        }

        void Right2Left(TreeNode node, int depth)
        {
            if (node != null)
            {
                var d = depths.GetValueOrDefault(node.val);
                depths[node.val] = Math.Max(d, maxRight);
                maxRight = Math.Max(depth, maxRight);
                Right2Left(node.right, depth + 1);
                Right2Left(node.left, depth + 1);
            }
        }
    }
}