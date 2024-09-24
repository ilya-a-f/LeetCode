public class Solution
{
    public char GetKthCharacter(RopeTreeNode root, int k)
    {
        for (var node = root; node != null;)
        {
            if (k <= node.val.Length)
                return node.val[k - 1];

            var sizeOfLeft = node.left == null ? 0 :
                Math.Max(node.left.len , node.left.val.Length);

            if (k <= sizeOfLeft)
            {
                node = node.left;
            }
            else
            {
                k -= sizeOfLeft;
                node = node.right;
            }
        }

        throw new IndexOutOfRangeException();
    }
}