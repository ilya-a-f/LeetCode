public class Solution
{
    public bool FlipEquiv(TreeNode root1, TreeNode root2)
    {
        return (root1, root2) switch
        {
            (null, null) => true,                
            (null, _) or (_, null) => false,
            (var l, var r) => l.val == r.val &&
            (
                FlipEquiv(l.left, r.left) && FlipEquiv(l.right, r.right) ||
                FlipEquiv(l.left, r.right) && FlipEquiv(l.right, r.left)
            ),
        };
    }
}