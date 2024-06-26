using System.Runtime.InteropServices;

public class Solution
{
    public TreeNode BalanceBST(TreeNode root)
    {
        var list = Dfs(root);        
        var span = CollectionsMarshal.AsSpan(list);
        return BuildTree(span);

        List<TreeNode> Dfs(TreeNode node, List<TreeNode> list = null)
        {
            list ??= new();

            if (node != null)
            {
                Dfs(node.left, list);
                list.Add(node);
                Dfs(node.right, list);
            }

            return list;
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