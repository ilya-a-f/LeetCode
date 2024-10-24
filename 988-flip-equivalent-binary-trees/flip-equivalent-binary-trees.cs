public class Solution
{
    public bool FlipEquiv(TreeNode root1, TreeNode root2)
    {    
        var seq1 = Enumerate(root1);
        var seq2 = Enumerate(root2);
        return seq1.SequenceEqual(seq2);
    }

    private IEnumerable<int?> Enumerate(TreeNode root)
    {
        var stack = new Stack<TreeNode>();
        stack.Push(root);

        while (stack.Any())
        {
            var node = stack.Pop();
            yield return node?.val;
            if (node != null)
            {
                if ((node.left?.val ?? -1) > (node.right?.val ?? -1))
                {
                    stack.Push(node.left);
                    stack.Push(node.right);
                }
                else
                {
                    stack.Push(node.right);
                    stack.Push(node.left);
                }
            }
        }
    }
}