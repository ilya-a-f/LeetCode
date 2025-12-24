public class Solution
{
    public int LongestZigZag(TreeNode root)
    {
        var result = 0;
        Dfs(root.left, 0, true);
        Dfs(root.right, 0, false);
        return result;

        void Dfs(TreeNode node, int length, bool isLeft)
        {
            if (node != null)
            {
                length += 1;
                result = Math.Max(result, length);
                Dfs(node.left, isLeft ? 0 : length, true);
                Dfs(node.right, isLeft ? length : 0, false);
            }
        }
    }
}