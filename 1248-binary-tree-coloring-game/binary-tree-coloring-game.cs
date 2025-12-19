public class Solution
{
    public bool BtreeGameWinningMove(TreeNode root, int n, int x)
    {
        var leftSubtreeCount = 0;
        var rightSubtreeCount = 0;
        CountNodes(root);
        var xSubtreeCount = leftSubtreeCount + rightSubtreeCount + 1;

        return
            leftSubtreeCount > n / 2 ||
            rightSubtreeCount > n / 2 ||
            xSubtreeCount <= n / 2;

        int CountNodes(TreeNode node)
        {
            if (node == null)
                return 0;

            var left = CountNodes(node.left);
            var right = CountNodes(node.right);

            if (node.val == x)
            {
                leftSubtreeCount = left;
                rightSubtreeCount = right;
            }

            return left + right + 1;
        }
    }
}