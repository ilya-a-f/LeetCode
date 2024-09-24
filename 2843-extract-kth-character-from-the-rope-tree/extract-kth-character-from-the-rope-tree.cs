public class Solution
{
    public char GetKthCharacter(RopeTreeNode root, int k)
    {
        while (root.val == string.Empty)
        {
            var sizeOfLeft = (root.left?.len + root.left?.val.Length) ?? 0;

            if (k <= sizeOfLeft)
            {
                root = root.left;
            }
            else
            {
                k -= sizeOfLeft;
                root = root.right;
            }
        }

        return root.val[k - 1];
    }
}