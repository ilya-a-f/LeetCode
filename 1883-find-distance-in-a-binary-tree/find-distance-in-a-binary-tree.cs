public class Solution
{
    public int FindDistance(TreeNode root, int p, int q)
    {
        var result = 0;
        if (p == q) return result;
        FindDistance(root, out var _);
        return result;

        void FindDistance(TreeNode node, out int? distance)
        {
            distance = null;
            if (node != null && result == 0)
            {
                FindDistance(node.left, out var left);
                FindDistance(node.right, out var right);

                var here = node.val == p || node.val == q;
                var found = Found(here, left.HasValue, right.HasValue);
                if (found == 1 || found == 2)
                {
                    distance = ((left + 1) ?? 0) + ((right + 1) ?? 0);
                    result = (found == 2) ? distance.Value : result;
                }
            }
        }

        int Found(params bool[] booleans)
        {
            return booleans.Count(b => b);
        }
    }
}