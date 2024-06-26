using System.Runtime.InteropServices;

public class Solution
{
    public TreeNode BalanceBST(TreeNode root)
    {
        var list = FlattenTree(root, new());
        var span = CollectionsMarshal.AsSpan(list);
        return BuildTree(span);
    }

    private List<TreeNode> FlattenTree(TreeNode node, List<TreeNode> list)
    {
        if (node != null)
        {
            FlattenTree(node.left, list);
            list.Add(node);
            FlattenTree(node.right, list);
        }

        return list;
    }

    private TreeNode BuildTree(ReadOnlySpan<TreeNode> span)
    {
        if (span.IsEmpty)
            return null;

        var mid = span.Length / 2;
        var node = span[mid];
        node.left = BuildTree(span[..mid++]);
        node.right = BuildTree(span[mid..]);
        return node;
    }
}