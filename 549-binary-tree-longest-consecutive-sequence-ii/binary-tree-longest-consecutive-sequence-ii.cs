public class Solution
{
    public int LongestConsecutive(TreeNode root)
    {
        var result = 0;
        Dfs(root, int.MaxValue);
        return result;

        (int, int) Dfs(TreeNode node, int value)
        {
            if (node == null)
                return (0, 0);

            var (leftInc, leftDec) = Dfs(node.left, node.val);
            var (rightInc, rightDec) = Dfs(node.right, node.val);
            result = Math.Max(result, leftInc + rightDec + 1);
            result = Math.Max(result, leftDec + rightInc + 1);

            var curInc = 0;
            var curDec = 0;

            if (node.val == value - 1)
                curInc = Math.Max(leftInc, rightInc) + 1;

            if (node.val == value + 1)
                curDec = Math.Max(leftDec, rightDec) + 1;

            return (curInc, curDec);
        }
    }
}