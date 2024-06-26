public class Solution
{
    public TreeNode BalanceBST(TreeNode root)
    {
        var list = new List<TreeNode>();
        Dfs(root);
        var arr = list.ToArray();
        return BuildTree(arr);

        void Dfs(TreeNode node)
        {
            if (node != null)
            {
                Dfs(node.left);
                list.Add(node);
                Dfs(node.right);
            }
        }

        TreeNode BuildTree(ReadOnlySpan<TreeNode> span)
        {
            if (span.IsEmpty)
                return null;

            var mid = span.Length / 2;
            var node = span[mid];
            node.left = BuildTree(span[..mid]);
            node.right = BuildTree(span[++mid..]);
            return node;
        }
    }
}