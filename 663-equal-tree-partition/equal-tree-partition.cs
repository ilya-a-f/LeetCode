public class Solution
{
    public bool CheckEqualTree(TreeNode root)
    {
        var sums = new HashSet<int>();
        var sum = SumDfs(root);
        return sums.Contains(sum);

        int SumDfs(TreeNode node)
        {
            if (node == null)
            {
                return 0;
            }

            var sum = node.val + SumDfs(node.left) + SumDfs(node.right);
            if (node != root)
            {
                sums.Add(sum * 2);
            }

            return sum;
        }
    }
}