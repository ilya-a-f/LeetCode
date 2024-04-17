using static System.StringComparison;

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
            if (node != null)
            {
                path = (char)(node.val + 'a') + path;
                if (node.left == null && node.right == null &&
                    string.Compare(path, smallest, Ordinal) < 0)
                {
                    smallest = path;
                }

                nodes.Push((node.left, path));
                nodes.Push((node.right, path));
            }
        }

        return smallest;
    }
}