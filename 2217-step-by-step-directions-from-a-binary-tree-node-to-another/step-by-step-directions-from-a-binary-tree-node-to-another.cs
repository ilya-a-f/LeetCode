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

        while (buf1.TryPop(out var pop))
            result.Append('U');

        while (buf2.TryPop(out var pop))
            result.Append(pop);

        return result.ToString();

        bool FindDirections(Stack<char> buf, TreeNode node, int value)
        {
            var callStack = new Stack<(TreeNode cur, int phase)>();
            callStack.Push((node, 0));
            bool found = false;

            while (callStack.Count > 0)
            {
                var (cur, phase) = callStack.Pop();

                if (phase == 0)                             // First visit: check value, then explore left
                {
                    if (cur.val == value) { found = true; continue; }

                    callStack.Push((cur, 1));               // Resume here when left subtree returns
                    if (cur.left != null)
                        callStack.Push((cur.left, 0));
                }
                else if (phase == 1)                        // Returned from left subtree
                {
                    if (found) { buf.Push('L'); continue; } // Found in left: record direction, propagate up

                    callStack.Push((cur, 2));               // Resume here when right subtree returns
                    if (cur.right != null)
                        callStack.Push((cur.right, 0));
                }
                else                                        // phase == 2: returned from right subtree
                {
                    if (found) buf.Push('R');               // Found in right: record direction, propagate up
                }
            }

            return found;
        }
    }
}