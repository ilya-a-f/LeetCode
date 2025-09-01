public class Solution
{
    private Dictionary<int, IList<TreeNode>> memo = new(); // Memoization for tree structures

    public IList<TreeNode> AllPossibleFBT(int n)
    {
        if (int.IsEvenInteger(n))
            return new List<TreeNode>();

        if (memo.ContainsKey(n)) // Return cached templates and clone them
            return memo[n].Select(tree => tree.Clone()).ToList();

        var result = new List<TreeNode>();

        if (n == 1)
        {
            result.Add(new TreeNode(0));
        }
        else
        {
            for (var left = 1; left < n; left += 2)
            {
                var right = n - left - 1;
                
                var leftTrees = AllPossibleFBT(left);   // Recursive call with memoization
                var rightTrees = AllPossibleFBT(right); // Recursive call with memoization

                foreach (var l in leftTrees)
                foreach (var r in rightTrees)
                {
                    var root = new TreeNode(0, l.Clone(), r.Clone()); // Clone to avoid shared references
                    result.Add(root);
                }
            }
        }

        memo[n] = result.Select(tree => tree.Clone()).ToList(); // Store templates in cache
        return result;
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