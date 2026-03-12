public class Solution
{
    public int KthLargestPerfectSubtree(TreeNode root, int k)
    {
        var subtreeSizes = new List<int>();
        Dfs(root);

        if (subtreeSizes.Count < k)
            return -1;

        subtreeSizes.Sort();
        return subtreeSizes[^k];

        (bool IsPerfect, int Height) Dfs(TreeNode root)
        {
            if (root == null)
                return (true, 0);

            var left = Dfs(root.left);
            var right = Dfs(root.right);
            var isPerfect = left.Height == right.Height;
            isPerfect &= left.IsPerfect && right.IsPerfect;
            var height = Math.Max(left.Height, right.Height) + 1;

            if (isPerfect)
                subtreeSizes.Add((1 << height) - 1);

            return (isPerfect, height);
        }
    }
}