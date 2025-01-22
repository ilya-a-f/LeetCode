public class Solution
{
    public char GetKthCharacter(RopeTreeNode root, int k) =>
        root.val != string.Empty ? root.val[k - 1] :
        (root.left?.len + root.left?.val.Length) switch
        {
            null => GetKthCharacter(root.right, k),
            int leftLen when k <= leftLen => GetKthCharacter(root.left, k),
            int leftLen when k  > leftLen => GetKthCharacter(root.right, k - leftLen),
        };
}