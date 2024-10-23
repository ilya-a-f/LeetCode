public class Solution
{
    public TreeNode ReplaceValueInTree(TreeNode root)
    {
        var sums = new List<int>();
        CalcSums(root, 0);
        //Console.WriteLine(string.Join(",", sums));
        ReplaceVals(root, 0, 0);
        return root;

        void CalcSums(TreeNode node, int depth)
        {
            if (sums.Count == depth)
                sums.Add(0);
            
            if (node != null)
            {
                sums[depth] += node.val;
                CalcSums(node.left, depth + 1);
                CalcSums(node.right, depth + 1);
            }
        }

        void ReplaceVals(TreeNode node, int depth, int val)
        {
            //Console.WriteLine($"node={node?.val} depth={depth} val={val}");
            if (node != null)
            {
                node.val = val;
                var sum = (node.left?.val ?? 0) + (node.right?.val ?? 0);
                val = sums[depth + 1] - sum;
                //Console.WriteLine($"sum={sum} val={val}");
                ReplaceVals(node.left, depth + 1, val);
                ReplaceVals(node.right, depth + 1, val);
            }
        }
    }
}