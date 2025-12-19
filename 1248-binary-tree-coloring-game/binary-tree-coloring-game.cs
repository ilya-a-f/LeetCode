public class Solution
{
    public bool BtreeGameWinningMove(TreeNode root, int n, int x)
    {
        return CanWin(root, out _);

        bool CanWin(TreeNode node, out int count)
        {
            count = 0;
            if (node == null)
                return false;

            if (CanWin(node.left, out var left) ||
                CanWin(node.right, out var right))
                return true;

            count = left + right + 1;
            return node.val == x &&
            (
                left > n / 2 ||
                right > n / 2 ||
                n - left - right - 1 > n / 2
            );
        }
    }
}