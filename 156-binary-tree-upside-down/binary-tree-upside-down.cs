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
    public TreeNode UpsideDownBinaryTree(TreeNode root)
    {
        TreeNode prev = null;
        TreeNode curr = root;
        TreeNode right = null;

        while (curr != null)
        {
            var next = curr.left;
            right = Reconnect(curr, prev, right);
            prev = curr;
            curr = next;
        }

        return prev;

        static TreeNode Reconnect(TreeNode node, TreeNode root, TreeNode prevRight)
        {
            var left = node.left;
            var right = node.right;
            node.right = root;
            node.left = prevRight;
            return right;
        }
    }
}