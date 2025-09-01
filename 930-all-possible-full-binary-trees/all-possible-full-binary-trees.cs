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
        if (n <= 0)
            return [];
        
        if (n == 1)
            return [new()];

        var result = new List<TreeNode>();

        for (var i = 1; i < n; i++)
        {
            var j = n - i - 1;

            foreach (var left in AllPossibleFBT(i))
            foreach (var right in AllPossibleFBT(j))
            {
                var root = new TreeNode();
                root.left = left;
                root.right = right;
                result.Add(root);
            }
        }

        return result;
    }
}