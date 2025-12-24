public class Solution
{
    public int LongestZigZag(TreeNode root)
    {
        var result = 0;
        CheckLeft(root.left, 1);
        CheckRight(root.right, 1);
        return result;

        void CheckLeft(TreeNode node, int length)
        {
            if (node != null)
            {
                result = Math.Max(result, length);
                CheckRight(node.right, length + 1);
                CheckLeft(node.left, 1);
            }
        }

        void CheckRight(TreeNode node, int length)
        {
            if (node != null)
            {
                result = Math.Max(result, length);
                CheckLeft(node.left, length + 1);
                CheckRight(node.right, 1);
            }
        }
    }
}