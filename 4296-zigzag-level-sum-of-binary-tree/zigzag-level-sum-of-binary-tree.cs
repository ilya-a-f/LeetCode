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

            // Hoist level-invariant parity check: was called 4× per node via IsOddInteger/IsEvenInteger
            var isOdd = int.IsOddInteger(level);

            while (curr.TryPop(out var node))
            {
                // Guard prevents evaluating stop conditions on every node after stop is set.
                // Original `stop |= expr` uses non-short-circuit `|`, so expr was always evaluated.
                if (!stop)
                {
                    stop = isOdd ? node.left == null : node.right == null;
                    if (!stop) result[^1] += node.val;
                }

                // second is always the complementary child; eliminates the IsEvenInteger call
                var first  = isOdd ? node.left  : node.right;
                var second = isOdd ? node.right : node.left;

                if (first  != null) next.Push(first);
                if (second != null) next.Push(second);
            }
        }

        return result;
    }
}