public class Solution
{
    public char GetKthCharacter(RopeTreeNode root, int k)
    {
        var stack = new Stack<RopeTreeNode>([root]);

        while (stack.TryPop(out var node))
        {
            var len = Math.Max(node.len, node.val.Length);
            if (k > len)
            {
                k -= len;
                continue;
            }

            if (k <= node.val.Length)
                return node.val[k - 1];

            if (node.right != null)
                stack.Push(node.right);

            if (node.left != null)
                stack.Push(node.left);
        }

        throw new Exception("Unreachable code");
    }
}