public class Solution
{
    public char GetKthCharacter(RopeTreeNode root, int k)
    {
        char result = '\0';
        Dfs(root);
        return result;
        
        bool Dfs(RopeTreeNode node)
        {
            if (node == null)
                return false;

            var len = Math.Max(node.len, node.val.Length);

            if (k > len)
            {
                k -= len;
                return false;
            }

            if (k <= node.val.Length)
            {
                result = node.val[k - 1];
                return true;
            }

            return Dfs(node.left) || Dfs(node.right);
        }
    }
}