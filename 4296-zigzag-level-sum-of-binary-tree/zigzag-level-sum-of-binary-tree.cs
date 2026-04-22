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
            var isOddLevel = int.IsOddInteger(level);

            while (curr.TryPop(out var node))
            {
                if (!stop)
                {
                    stop |= isOddLevel && node.left == null;
                    stop |= !isOddLevel && node.right == null;
                    result[^1] += stop ? 0 : node.val;
                }

                var first = isOddLevel ? node.left : node.right;
                var second = isOddLevel ? node.right : node.left;

                if (first != null)
                    next.Push(first);

                if (second != null)
                    next.Push(second);
            }
        }

        return result;
    }
}