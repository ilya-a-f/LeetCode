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
            var isOdd = int.IsOddInteger(level);
            var isEven = int.IsEvenInteger(level);

            while (curr.TryPop(out var node))
            {
                stop |= isOdd && node.left == null;
                stop |= isEven && node.right == null;
                result[^1] += stop ? 0 : node.val;

                var first = isOdd ? node.left : node.right;
                var second = isEven ? node.left : node.right;

                if (first != null)
                    next.Push(first);

                if (second != null)
                    next.Push(second);
            }
        }

        return result;
    }
}