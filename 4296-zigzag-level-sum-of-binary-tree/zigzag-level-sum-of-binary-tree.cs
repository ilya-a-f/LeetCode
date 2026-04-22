public class Solution
{
    public IList<long> ZigzagLevelSum(TreeNode root)
    {
        var curr = new Stack<TreeNode>();
        var next = new Stack<TreeNode>();
        var result = new List<long>();
        next.Push(root);

        for (var level = 1; next.Count > 0; level++)
        {
            (curr, next) = (next, curr);
            var stop = false;
            result.Add(0);

            while (curr.TryPop(out var node))
            {
                stop |= int.IsOddInteger(level) && node.left == null;
                stop |= int.IsEvenInteger(level) && node.right == null;
                result[^1] += stop ? 0 : node.val;

                if (node.left != null && int.IsOddInteger(level))
                    next.Push(node.left);

                if (node.right != null)
                    next.Push(node.right);

                if (node.left != null && int.IsEvenInteger(level))
                    next.Push(node.left);
            }
        }

        return result;
    }
}