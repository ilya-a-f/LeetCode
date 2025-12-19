public class Solution
{
    public bool BtreeGameWinningMove(TreeNode root, int n, int x)
    {
        var result = false;
        CountNodes(root);
        return result;

        int CountNodes(TreeNode node)
        {
            if (node == null)
                return 0;

            var left = CountNodes(node.left);
            var right = CountNodes(node.right);

            if (node.val == x)
            {
                result |=
                    left > n / 2 ||
                    right > n / 2 ||
                    left + right + 1 <= n / 2;
            }

            return left + right + 1;
        }
    }
}