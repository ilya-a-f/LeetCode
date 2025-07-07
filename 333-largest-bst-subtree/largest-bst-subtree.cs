public class Solution
{
    public int LargestBSTSubtree(TreeNode root)
    {
        var result = 0;
        LargestBSTSubtreeDfs(root);
        return result;

        Subtree LargestBSTSubtreeDfs(TreeNode node)
        {
            if (node == null)
            {
                return Subtree.Null;
            }

            var left = LargestBSTSubtreeDfs(node.left);
            var right = LargestBSTSubtreeDfs(node.right);
            var subtree = Subtree.Combine(node, left, right);

            if (subtree.IsBst)
            {
                result = Math.Max(result, subtree.Count);
            }

            return subtree;
        }
    }

    public class Subtree
    {
        public int Low { get; init; }
        public int High { get; init; }
        public int Count { get; init; }
        public bool IsBst { get; init; }

        private Subtree() { }

        public static Subtree Combine(
            TreeNode root, Subtree left, Subtree right) => new()
        {
            Low  = Math.Min(root.val, left.Low),
            High = Math.Max(root.val, right.High),
            Count = left.Count + right.Count + 1,
            IsBst = left.IsBst && right.IsBst &&
                left.High < root.val && root.val < right.Low,
        };

        public static Subtree Null { get; } = new()
        {
            Low = int.MaxValue,
            High = int.MinValue,
            Count = 0,
            IsBst = true,
        };
    }
}