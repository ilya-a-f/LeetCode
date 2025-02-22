public class Solution
{
    public TreeNode RecoverFromPreorder(string traversal)
    {
        var root = null as TreeNode;
        var stack = new Stack<TreeNode>();

        foreach (var (val, depth) in Parse(traversal))
        {
            while (stack.Count > depth)
                stack.Pop();

            var node = new TreeNode(val);
            if (stack.TryPeek(out var peek))
                (peek.left == null ? ref peek.left : ref peek.right) = node;

            stack.Push(node);
            root ??= node;
        }

        return root;
    }

    public IEnumerable<(int val, int depth)> Parse(string traversal)
    {
        for (var i = 0; i < traversal.Length;)
        {
            var (val, depth) = (0, 0);

            for (; i < traversal.Length && traversal[i] == '-'; i++)
                depth += 1;

            for (; i < traversal.Length && traversal[i] != '-'; i++)
                val = val * 10 + traversal[i] - '0';

            yield return (val, depth);
        }
    }
}