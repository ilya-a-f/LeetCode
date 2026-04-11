public class Solution
{
    public int LongestConsecutive(TreeNode root)
    {
        var result = 0;
        Dfs(root, 0);
        return result;

        (int, int) Dfs(TreeNode node, int value)
        {
            if (node == null)
                return (0, 0);

            var (leftInc, leftDec) = Dfs(node.left, node.val);
            var (rightInc, rightDec) = Dfs(node.right, node.val);
            var maxInc = Math.Max(leftInc, rightInc);
            var maxDec = Math.Max(leftDec, rightDec);
            var curInc = node.val == value - 1 ? maxInc + 1 : 0;
            var curDec = node.val == value + 1 ? maxDec + 1 : 0;
            result = Math.Max(result, leftInc + rightDec + 1);
            result = Math.Max(result, leftDec + rightInc + 1);
            return (curInc, curDec);
        }
    }
}