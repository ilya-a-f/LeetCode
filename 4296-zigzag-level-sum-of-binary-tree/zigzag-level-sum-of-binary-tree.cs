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
                stop |= int.IsOddInteger(level) && node.left == null;
                stop |= int.IsEvenInteger(level) && node.right == null;

                var first = int.IsOddInteger(level) ? node.left : node.right;
                var second = int.IsEvenInteger(level) ? node.left : node.right;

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