public class Solution
{
    public int AverageOfSubtree(TreeNode root)
    {
        var result = 0;
        AverageOfSubtreeDfs(root);
        return result;

        (int sum, int count) AverageOfSubtreeDfs(TreeNode node)
        {
            if (node == null)
            {
                return (sum: 0, count: 0);
            }

            var (sumL, countL) = AverageOfSubtreeDfs(node.left);
            var (sumR, countR) = AverageOfSubtreeDfs(node.right);

            var sumN = sumL + sumR + node.val;
            var countN = countL + countR + 1;
            var avgN = sumN / countN;

            if (avgN == node.val)
            {
                result += 1;
            }
            
            return (sumN, countN);
        }
    }
}