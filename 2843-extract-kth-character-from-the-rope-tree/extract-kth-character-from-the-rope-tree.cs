public class Solution
{
    public char GetKthCharacter(RopeTreeNode root, int k)
    {
        while (string.IsNullOrEmpty(root.val))
        {
            var leftLen = root.left == null ? 0 :
                Math.Max(root.left.len, root.left.val.Length);

            if (k <= leftLen)
            {
                root = root.left;
            }
            else
            {
                k -= leftLen;
                root = root.right;
            }
        }

        return root.val[k - 1];
    }
}