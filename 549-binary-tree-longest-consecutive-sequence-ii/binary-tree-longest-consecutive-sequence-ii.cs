public class Solution
{
    public int LongestConsecutive(TreeNode root)
    {
        var result = 0;
        Dfs(root, 0);
        return result;

        (int Inc, int Dec) Dfs(TreeNode node, int value)
        {
            if (node == null)
                return (0, 0);

            var left = Dfs(node.left, node.val);
            var right = Dfs(node.right, node.val);

            var maxInc = Math.Max(left.Inc, right.Inc);
            var maxDec = Math.Max(left.Dec, right.Dec);

            var curInc = node.val == value - 1 ? maxInc + 1 : 0;
            var curDec = node.val == value + 1 ? maxDec + 1 : 0;

            result = Math.Max(result, left.Inc + right.Dec + 1);
            result = Math.Max(result, left.Dec + right.Inc + 1);

            return (curInc, curDec);
        }
    }
}