public class Solution
{
    HashSet<TreeNode> visited = new();

    public TreeNode CorrectBinaryTree(TreeNode root)
    {
        if (root == null || visited.Contains(root.right))
        {
            return null;
        }

        visited.Add(root);
        root.right = CorrectBinaryTree(root.right);
        root.left = CorrectBinaryTree(root.left);
        return root;
    }
}