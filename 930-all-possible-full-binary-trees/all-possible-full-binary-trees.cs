public class Solution
{
    public IList<TreeNode> AllPossibleFBT(int n)
    {
        if (int.IsEvenInteger(n))
            return [];

        var trees = new List<TreeNode>[n + 1];
        foreach (ref var tree in trees.AsSpan())
            tree = new();

        trees[1].Add(new());

        for (var nodes = 3; nodes <= n; nodes += 2)
        for (var left = 1; left < nodes; left += 2)
        {
            var right = nodes - left - 1;

            foreach (var l in trees[left])
            foreach (var r in trees[right])
            {
                var (lClone, rClone) = (l.Clone(), r.Clone());
                var root = new TreeNode(0, lClone, rClone);
                trees[nodes].Add(root);
            }
        }

        return trees[n];
    }
}

public static class Extensions
{
    public static TreeNode Clone(this TreeNode node) =>
        node == null
            ? null
            : new TreeNode(
                node.val,
                node.left.Clone(),
                node.right.Clone());
}