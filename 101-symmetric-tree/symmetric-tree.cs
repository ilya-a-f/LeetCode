public class Solution
{
    public bool IsSymmetric(TreeNode root)
    {
        if (root == null)
        {
            return true;
        }

        var stack = new Stack<(TreeNode, TreeNode)>();
        stack.Push((root.left, root.right));

        while (stack.Any())
        {
            switch (stack.Pop())
            {
                case (null, null):
                    continue;

                case (null, _) or (_, null):
                    return false;

                case (TreeNode l, TreeNode r) when l.val != r.val:
                    return false;

                case (TreeNode l, TreeNode r) when l.val == r.val:
                    stack.Push((l.left, r.right));
                    stack.Push((l.right, r.left));
                    break;
            }
        }

        return true;
    }
}