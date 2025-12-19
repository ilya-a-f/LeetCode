public class Solution
{
    public bool BtreeGameWinningMove(TreeNode root, int n, int x)
    {
        var canWin = false;
        CountNodes(root);
        return canWin;

        int CountNodes(TreeNode node)
        {
            if (node == null)
                return 0;

            var left = CountNodes(node.left);
            var right = CountNodes(node.right);

            if (node.val == x)
            {
                canWin |= left > n / 2;
                canWin |= right > n / 2;
                canWin |= n - left - right - 1 > n / 2;
            }

            return left + right + 1;
        }
    }
}