public class Solution
{
    public TreeNode RecoverFromPreorder(string traversal)
    {
        var stack = new Stack<TreeNode>();

        foreach (var (val, depth) in Parse(traversal))
        {
            var node = new TreeNode(val);

            if (depth == stack.Count)
            {
                if (stack.TryPeek(out var peek))
                    peek.left = node;

                stack.Push(node);
            }
            else
            {
                while (stack.Count != depth)
                    stack.Pop();
                
                if (stack.TryPeek(out var peek))
                    peek.right = node;
                
                stack.Push(node);                
            }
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
            var val = 0;
            var depth = 0;

            while (i < traversal.Length && traversal[i] == '-')
            {
                depth += 1;
                i += 1;
            }

            while (i < traversal.Length && traversal[i] != '-')
            {
                val = val * 10 + traversal[i] - '0';
                i += 1;
            }

            yield return (val, depth);
        }
    }
}