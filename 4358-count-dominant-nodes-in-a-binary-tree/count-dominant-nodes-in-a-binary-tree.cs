public class Solution
{
    public int CountDominantNodes(TreeNode root)
    {
        var result = 0;
        var nodes = new Stack<(TreeNode, bool)>();
        var maxValues = new Stack<int>();
        nodes.Push((root, false));

        while (nodes.Count > 0)
        {
            var (node, visited) = nodes.Pop();

            if (!visited)
            {
                nodes.Push((node, true));

                if (node.left != null)
                    nodes.Push((node.left, false));
                    
                if (node.right != null)                    
                    nodes.Push((node.right, false));
            }

            if (visited)
            {
                var max = node.val;

                if (node.left != null)
                    max = Math.Max(maxValues.Pop(), max);

                if (node.right != null)
                    max = Math.Max(maxValues.Pop(), max);

                if (node.val == max)
                    result += 1;

                maxValues.Push(max);
            }
        }

        return result;
    }
}