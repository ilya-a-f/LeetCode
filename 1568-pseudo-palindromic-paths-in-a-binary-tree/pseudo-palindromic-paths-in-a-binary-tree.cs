public class Solution
{
    public int PseudoPalindromicPaths(TreeNode root, int mask = 0)
    {
        if (root == null)
            return 0;

        mask ^= 1 << root.val;

        if (root.left == null && root.right == null)
        {
            if (mask == 0 || int.PopCount(mask) == 1)
                return 1;
        }

        return PseudoPalindromicPaths(root.left, mask)
            + PseudoPalindromicPaths(root.right, mask);
    }
}