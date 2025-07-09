public class Solution
{
    public TreeNode InorderSuccessor(TreeNode root, TreeNode p)
    {
        TreeNode successor = null;
        TreeNode node = root;

        while (node != null)
        {
            if (node.val > p.val)
            {
                successor = node;
                node = node.left;
            }
            else
            {
                node = node.right;
            }
        }

        return successor;
    }
}