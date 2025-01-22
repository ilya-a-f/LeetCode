public class Solution
{
    public char GetKthCharacter(RopeTreeNode root, int k)
    {
        while (string.IsNullOrEmpty(root.val))
        {
            var leftLen = root.left?.len ?? 0;
            leftLen += root.left?.val.Length ?? 0;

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