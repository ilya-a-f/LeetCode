public class Solution
{
    public string SmallestFromLeaf(TreeNode root)
    {
        var smallest = "|";
        var nodes = new Stack<(TreeNode, string)>();
        nodes.Push((root, string.Empty));

        while (nodes.Any())
        {
            var (node, path) = nodes.Pop();
            path = (char)(node.val + 'a') + path;

            if (node.left is null && node.right is null &&
                string.CompareOrdinal(path, smallest) < 0)
            {
                smallest = path;
            }

            if (node.left is not null)
            {
                nodes.Push((node.left, path));
            }

            if (node.right is not null)
            {
                nodes.Push((node.right, path));
            }
        }

        return smallest;
    }
}