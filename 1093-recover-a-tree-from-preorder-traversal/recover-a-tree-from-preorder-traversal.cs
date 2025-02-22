/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */
public class Solution
{
    public TreeNode RecoverFromPreorder(string traversal)
    {
        var root = null as TreeNode;
        var stack = new Stack<TreeNode>();

        foreach (var (val, depth) in Parse(traversal))
        {
            var node = new TreeNode(val);
            root ??= node;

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