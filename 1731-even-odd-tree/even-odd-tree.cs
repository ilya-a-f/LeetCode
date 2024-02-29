public class Solution
{
    public bool IsEvenOddTree(TreeNode root)
    {
        var lastValues = new Dictionary<int, int>();
        var nodes = new Stack<(TreeNode, int)>();
        nodes.Push((root, 0));

        while (nodes.Any())
        {
            var (node, level) = nodes.Pop();
            if (node == null)
            {
                continue;
            }

            if (IsEven(node.val) == IsEven(level))
            {
                return false;
            }

            if (lastValues.ContainsKey(level))
            {
                var lastValue = lastValues[level];

                if (IsEven(level) && lastValue >= node.val ||
                   !IsEven(level) && lastValue <= node.val)
                {
                    return false;
                }
            }

            lastValues[level] = node.val;
            nodes.Push((node.right, level + 1));
            nodes.Push((node.left, level + 1));
        }

        return true;
    }

    private static bool IsEven(int n) => (n & 1) == 0;
}