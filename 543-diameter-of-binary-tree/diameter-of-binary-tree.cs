public class Solution
{
    public int DiameterOfBinaryTree(TreeNode root)
    {
        var maxDiameter = 0;
        DiameterOfBinaryTreeDfs(root);
        return maxDiameter;

        int DiameterOfBinaryTreeDfs(TreeNode node)
        {
            if (node == null)
            {
                return 0;
            }

            var heightL = DiameterOfBinaryTreeDfs(node.left);
            var heightR = DiameterOfBinaryTreeDfs(node.right);
            maxDiameter = Math.Max(maxDiameter, heightL + heightR);
            var heightN = Math.Max(heightL, heightR) + 1;
            return heightN;
        }
    }
}