public class Solution
{
    public int PseudoPalindromicPaths(TreeNode root, int mask = 0)
    {
        var result = 0;
        mask ^= 1 << root.val;

        if (root.left == null && root.right == null)
        {
            if (mask == 0 || int.PopCount(mask) == 1)
                result += 1;
        }

        if (root.left != null)
            result += PseudoPalindromicPaths(root.left, mask);

        if (root.right != null)
            result += PseudoPalindromicPaths(root.right, mask);

        mask ^= 1 << root.val;
        return result;
    }
}