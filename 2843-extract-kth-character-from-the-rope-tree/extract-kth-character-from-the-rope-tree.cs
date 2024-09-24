public class Solution
{
    public char GetKthCharacter(RopeTreeNode root, int k)
    {
        var result = '\0';
        var found = Search(root);
        return found ? result : throw new Exception("Not found");

        bool Search(RopeTreeNode node)
        {
            if (node == null)
                return false;

            var len = Math.Max(node.len, node.val.Length);

            if (k > len)
            {
                k -= len;
                return false;
            }

            if (k - 1 < node.val.Length)
            {
                result = node.val[k - 1];
                return true;
            }

            return Search(node.left) || Search(node.right);
        }
    }
}