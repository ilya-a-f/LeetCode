/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */
public class Solution
{
    public IList<TreeNode> AllPossibleFBT(int n)    
    {
        var trees = new List<TreeNode>[n + 1];
        foreach (ref var tree in trees.AsSpan())
            tree = new();

        trees[1] = [new()];
        
        for (var nodes = 3; nodes <= n; nodes += 2)
        for (var left = 1; left < nodes; left += 2)
        {
            var right = nodes - left - 1;
            foreach (var l in trees[left])
            foreach (var r in trees[right])
            {
                var root = new TreeNode(0, l, r);
                trees[nodes].Add(root.Clone());
            }
        }

        return trees[n];
    }
}

public static class Extensions
{
    public static TreeNode Clone(this TreeNode node) => node == null ? null :
        new TreeNode(node.val, node.left.Clone(), node.right.Clone());
}