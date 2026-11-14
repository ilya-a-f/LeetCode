public class Solution
{
    public int CountDominantNodes(TreeNode root) =>
        CountDominantNodes(root, out _);

    public int CountDominantNodes(TreeNode root, out int maxValue)
    {
        maxValue = int.MinValue;

        if (root == null)
            return 0;
        
        var countL = CountDominantNodes(root.left,  out var maxL);
        var countR = CountDominantNodes(root.right, out var maxR);

        maxValue = root.val;
        maxValue = Math.Max(maxValue, maxL);
        maxValue = Math.Max(maxValue, maxR);
        var isDominant = root.val == maxValue;

        return countL + countR + (isDominant ? 1 : 0);
    }
}