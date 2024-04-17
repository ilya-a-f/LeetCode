public class Solution
{
    public string SmallestFromLeaf(TreeNode root)
    {
        var nodes = new Stack<(TreeNode node, TreeNode parent)>();
        var parents = new Dictionary<TreeNode, TreeNode>();
        var smallest = null as TreeNode;
        nodes.Push((root, null));

        // search smallest
        while (nodes.Any())
        {
            var (node, parent) = nodes.Pop();
            if (node != null)
            {
                parents[node] = parent;
                if (node.left == null && node.right == null)
                {
                    smallest = GetSmaller(smallest, node, parents);
                }

                nodes.Push((node.left, node));
                nodes.Push((node.right, node));
            }
        }

        // build result
        var buffer = new StringBuilder();
        while (smallest != null)
        {
            buffer.Append((char)(smallest.val + 'a'));
            smallest = parents[smallest];
        }

        return buffer.ToString();
    }

    // compares two lists and
    // returns a lexicographically smaller one
    public TreeNode GetSmaller(
        TreeNode headX, TreeNode headY,
        Dictionary<TreeNode, TreeNode> parents)
    {
        if (headX == null || headY == null)
        {
            return headX ?? headY;
        }

        var currX = headX;
        var currY = headY;

        while (currX != null && currY != null)
        {
            if (currX.val < currY.val)
            {
                return headX;
            }

            if (currX.val > currY.val)
            {
                return headY;
            }

            currX = parents[currX];
            currY = parents[currY];
        }

        return (currX == null) ? headX : headY;
    }
}