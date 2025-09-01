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
        var trees = Array.ConvertAll(new int[n + 1], _ => new List<TreeNode>());
        trees[1] = [new()];

        for (var nodes = 3; nodes <= n; nodes += 2)
        {
            trees[nodes] = new();

            for (var left = 1; left < nodes; left += 2)
            {
                var right = nodes - left - 1;
                foreach (var l in trees[left])
                foreach (var r in trees[right])
                {
                    trees[nodes].Add(new (0, l.Clone(), r.Clone()));
                }
            }
        }    

        return trees[n] ?? new();
    }
}

public static class Extensions
{
    public static TreeNode Clone(this TreeNode node) => node == null ? null :
        new TreeNode(node.val, node.left.Clone(), node.right.Clone());
}