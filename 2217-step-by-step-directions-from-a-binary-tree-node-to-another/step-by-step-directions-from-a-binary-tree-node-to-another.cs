public class Solution
{
    public string GetDirections(TreeNode root, int startValue, int destValue)
    {
        var buf1 = new Stack<char>();
        var buf2 = new Stack<char>();
        FindDirections(buf1, root, startValue);
        FindDirections(buf2, root, destValue);

        while (buf1.TryPeek(out var peek1)
            && buf2.TryPeek(out var peek2)
            && peek1 == peek2)
        {
            buf1.Pop();
            buf2.Pop();
        }

        var length = buf1.Count + buf2.Count;
        var result = new StringBuilder(length);

        while (buf1.TryPop(out _))
            result.Append('U');

        while (buf2.TryPop(out var pop))
            result.Append(pop);

        return result.ToString();

        bool FindDirections(Stack<char> buf, TreeNode node, int value)
        {           
            if (node.val == value)
            {
                return true;
            }            

            if (node.left != null && FindDirections(buf, node.left, value))
            {
                buf.Push('L');
                return true;
            }               

            if (node.right != null && FindDirections(buf, node.right, value))
            {
                buf.Push('R');
                return true;
            }

            return false;
        }
    }
}

            