public class Solution
{
    public char GetKthCharacter(RopeTreeNode root, int k)
    {
        while (!root.IsLeaf())
        {
            var leftSize = root.left.GetSize();

            if (k <= leftSize)
            {
                root = root.left;
            }
            else
            {
                k -= leftSize;
                root = root.right;
            }
        }

        return root.val[k - 1];
    }
}

public static class Extensions
{
    public static int GetSize(this RopeTreeNode node) => node switch
    {
        _ when node is null => 0,
        _ when node.IsInternal() => node.len,
        _ when node.IsLeaf() => node.val.Length,
        _ => throw new InvalidOperationException(),
    };

    public static bool IsLeaf(this RopeTreeNode node) =>
        (node.left == null && node.right == null) &&
        node.len == 0 && !string.IsNullOrEmpty(node.val);

    public static bool IsInternal(this RopeTreeNode node) =>
        !(node.left == null && node.right == null) &&
        node.len > 0 && string.IsNullOrEmpty(node.val);
}