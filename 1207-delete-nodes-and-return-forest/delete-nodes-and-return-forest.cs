public class Solution
{
    public IList<TreeNode> DelNodes(TreeNode root, int[] to_delete)
    {
        var toDelete = to_delete.ToHashSet();
        var result = new List<TreeNode>();
        root = DelNodesDfs(root, true);
        return result;

        TreeNode DelNodesDfs(TreeNode node, bool isRoot)
        {
            if (node == null)
                return null;

            var deleted = toDelete.Contains(node.val);
            node.left = DelNodesDfs(node.left, deleted);
            node.right = DelNodesDfs(node.right, deleted);

            if (!deleted && isRoot)
                result.Add(node);

            return deleted ? null : node;
        }
    }
}