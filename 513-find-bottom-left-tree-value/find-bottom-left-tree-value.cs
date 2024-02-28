public class Solution
{
    public int FindBottomLeftValue(TreeNode root)
    {
        var lastLevel = int.MinValue;
        var leftValue = int.MinValue;
        var nodes = new Stack<(TreeNode, int)>();
        nodes.Push((root, 0));

        while (nodes.Any())
        {
            var (node, level) = nodes.Pop();
            if (node != null)
            {
                if (lastLevel <= level)
                {
                    lastLevel = level;
                    leftValue = node.val;
                }

                nodes.Push((node.left, level + 1));
                nodes.Push((node.right, level + 1));
            }
        }

        return leftValue;
    }
}