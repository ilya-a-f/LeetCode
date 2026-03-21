public class Solution
{
    public string GetDirections(TreeNode root, int startValue, int destValue)
    {
        var buf1 = new Stack<char>();
        var buf2 = new Stack<char>();

        // Single DFS finds both targets simultaneously instead of two separate passes
        FindDirections(root);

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

        // Returns bitmask: bit 0 = startValue found, bit 1 = destValue found
        int FindDirections(TreeNode node)
        {
            if (node == null) return 0;

            int found = 0;
            if (node.val == startValue) found |= 1;
            if (node.val == destValue) found |= 2;

            // Search left subtree, push directions to the appropriate buffer(s)
            int leftFound = FindDirections(node.left);
            if ((leftFound & 1) != 0 && (found & 1) == 0) { buf1.Push('L'); found |= 1; }
            if ((leftFound & 2) != 0 && (found & 2) == 0) { buf2.Push('L'); found |= 2; }

            // Short-circuit: both targets found, skip the entire right subtree
            if (found == 3) return 3;

            // Search right subtree only if at least one target is still missing
            int rightFound = FindDirections(node.right);
            if ((rightFound & 1) != 0 && (found & 1) == 0) { buf1.Push('R'); found |= 1; }
            if ((rightFound & 2) != 0 && (found & 2) == 0) { buf2.Push('R'); found |= 2; }

            return found;
        }
    }
}