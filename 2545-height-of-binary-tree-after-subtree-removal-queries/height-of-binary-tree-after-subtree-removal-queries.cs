public class Solution
{
    public int[] TreeQueries(TreeNode root, int[] queries)
    {
        var depths = new Dictionary<int, int>();
        var maxLeft = 0;
        var maxRight = 0;
        Left2Right(root, 0);
        Right2Left(root, 0);
        return Array.ConvertAll(queries, q => depths[q]);

        void Left2Right(TreeNode node, int depth)
        {
            if (node != null)
            {
                depths.TryAdd(node.val, 0);
                depths[node.val] = Math.Max(depths[node.val], maxLeft);
                maxLeft = Math.Max(maxLeft, depth);
                Left2Right(node.left, depth + 1);
                Left2Right(node.right, depth + 1);
            }
        }

        void Right2Left(TreeNode node, int depth)
        {
            if (node != null)
            {
                depths.TryAdd(node.val, 0);
                depths[node.val] = Math.Max(depths[node.val], maxRight);
                maxRight = Math.Max(maxRight, depth);
                Right2Left(node.right, depth + 1);
                Right2Left(node.left, depth + 1);
            }
        }
    }
}