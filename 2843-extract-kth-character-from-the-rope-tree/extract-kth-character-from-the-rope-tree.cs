public class Solution
{
    public char GetKthCharacter(RopeTreeNode root, int k)
    {
        var result = '$';
        return Search(root) ? result:
            throw new Exception("Not found");

        bool Search(RopeTreeNode node)
        {
            switch (k)
            {
                case var _ when node == null:
                    return false;

                case var _ when IsInternal(node) && k > node.len:
                    k -= node.len;
                    return false;
                
                case var _ when IsInternal(node) && k <= node.len:
                    return Search(node.left) || Search(node.right);

                case var _ when IsLeaf(node) && k > node.val.Length:
                    k -= node.val.Length;
                    return false;

                case var _ when IsLeaf(node) && k <= node.val.Length:
                    result = node.val[k - 1];
                    return true;

                default:
                    throw new Exception("Unreachable code");
            }
        }

        bool IsInternal(RopeTreeNode node) => node.len > 0;

        bool IsLeaf(RopeTreeNode node) => node.len == 0;
    }
}