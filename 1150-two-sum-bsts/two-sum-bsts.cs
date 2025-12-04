public class Solution
{
    public bool TwoSumBSTs(TreeNode root1, TreeNode root2, int target)
    {
        var enum1 = Enumerate(root1, false).GetEnumerator();
        var enum2 = Enumerate(root2, true).GetEnumerator();
        var hasNext = enum1.MoveNext() && enum2.MoveNext();
        var found = false;
        
        while (!found && hasNext)
        {
            var sum = enum1.Current + enum2.Current;
            found = sum == target;
            hasNext = (sum < target) ? enum1.MoveNext() : enum2.MoveNext();
        }

        return found;
    }

    private IEnumerable<int> Enumerate(TreeNode node, bool reverse)
    {
        var stack = new Stack<TreeNode>();
        while (node != null || stack.Any())
        {
            if (node != null)
            {
                stack.Push(node);
                node = reverse ? node.right : node.left;
            }
            else
            {
                node = stack.Pop();
                yield return node.val;
                node = reverse ? node.left : node.right;
            }
        }
    }
}