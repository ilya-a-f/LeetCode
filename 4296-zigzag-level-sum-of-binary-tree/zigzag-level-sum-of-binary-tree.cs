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
            result.Add(0);
            var stop = false;
            (curr, next) = (next, curr);

            while (curr.TryPop(out var node))
            {
                var first = node.left;
                var second = node.right;

                if (int.IsOddInteger(level))
                {
                    stop |= node.left == null;
                }
                else
                {
                    stop |= node.right == null;
                    (first, second) = (second, first);

                }

                result[^1] += stop ? 0 : node.val;

                if (first != null)
                    next.Push(first);

                if (second != null)
                    next.Push(second);
            }
        }

        return result;
    }
}