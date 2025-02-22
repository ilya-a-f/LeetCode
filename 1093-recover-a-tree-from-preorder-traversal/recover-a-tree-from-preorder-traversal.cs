public class Solution
{
    public TreeNode RecoverFromPreorder(string traversal)
    {
        var stack = new Stack<TreeNode>();

        foreach (var (val, depth) in Parse(traversal))
        {
            while (stack.Count > depth)
                stack.Pop();

            if (stack.TryPeek(out var peek))
            {
                ref var node = ref peek.left;
                if (node != null)
                    node = ref peek.right;

                stack.Push(node = new(val));
            }
            else
                stack.Push(new(val));
        }

        TreeNode root = null;
        while (stack.TryPop(out var pop))
            root = pop;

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