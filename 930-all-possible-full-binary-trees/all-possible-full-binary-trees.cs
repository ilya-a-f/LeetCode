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
public class Solution {

    Dictionary<int, List<TreeNode>>  map = new();

    public IList<TreeNode> AllPossibleFBT(int n) {
      
        var result = new List<TreeNode>();

        if(n==1)
        {
           return new List<TreeNode>(){new TreeNode()};
        }

        // i nodes on the left , 1 root node so n-i-1 right nodes
        // i goes till <n since all the nodes cannot be on the left
        // we need at least 1 node on the right and 1 for the root
        // so max left nodes can be n-2 hence i <n-1
        for(int i = 1; i <=n-2; i += 2)
        {
            var left = AllPossibleFBT(i);
            var right = AllPossibleFBT(n-i-1);

            foreach(var l in left)
            {
                foreach(var r in right)
                {
                    result.Add(new TreeNode(0,l,r));
                }
            }
        }

        return result;
    }
}