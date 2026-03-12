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

        static (bool IsPerfect, int Size) Dfs(TreeNode node, List<int> sizes)
        {
            if (node == null)
                return (true, 0);

            var left = Dfs(node.left, sizes);
            var right = Dfs(node.right, sizes);
            var size = left.Size + right.Size + 1;
            var isPerfect = left.Size == right.Size
                && left.IsPerfect && right.IsPerfect;

            if (isPerfect)
                sizes.Add(size);

            return (isPerfect, size);
        }
    }
}