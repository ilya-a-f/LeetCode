using static System.Runtime.CompilerServices.Unsafe;

public class Solution
{
    public TreeNode RecoverFromPreorder(string traversal)
    {
        var root = null as TreeNode;
        var stack = new Stack<TreeNode>();

        foreach (var (depth, val) in Parse(traversal))
        {
            while (stack.Count > depth)
                stack.Pop();

            var node = new TreeNode(val);
            if (stack.TryPeek(out var peek))
                RefEmptyChild(peek) = node;

            stack.Push(node);
            root ??= node;
        }

        return root;
    }

    public ref TreeNode RefEmptyChild(TreeNode node)
    {
        if (node.left == null)
            return ref node.left;
        else if (node.right == null)
            return ref node.right;
        else
            return ref NullRef<TreeNode>();
    }

    public IEnumerable<(int depth, int val)> Parse(string traversal)
    {
        for (var i = 0; i < traversal.Length;)
        {
            var (depth, val) = (0, 0);

            for (; i < traversal.Length && traversal[i] == '-'; i++)
                depth += 1;

            for (; i < traversal.Length && traversal[i] != '-'; i++)
                val = val * 10 + traversal[i] - '0';

            yield return (depth, val);
        }
    }
}