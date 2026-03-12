public class Solution
{
    public int KthLargestPerfectSubtree(TreeNode root, int k)
    {
        var sizes = new List<int>();
        Dfs(root, sizes);

        if (sizes.Count < k)
            return -1;

        sizes.Sort();
        return sizes[^k];

        static (bool IsPerfect, int Height) Dfs(TreeNode node, List<int> sizes)
        {
            if (node == null)
                return (true, 0);

            var left = Dfs(node.left, sizes);
            var right = Dfs(node.right, sizes);
            var isPerfect = left.Height == right.Height;
            isPerfect &= left.IsPerfect && right.IsPerfect;
            var height = Math.Max(left.Height, right.Height) + 1;

            if (isPerfect)
                sizes.Add((1 << height) - 1);

            return (isPerfect, height);
        }
    }
}