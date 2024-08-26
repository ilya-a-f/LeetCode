public class Solution
{
    public IList<int> Postorder(Node root)
    {
        var stack = new Stack<(Node, int)>();
        var result = new List<int>();
        stack.Push((root, 0));

        while (root != null && stack.Any())
        {
            var (node, child) = stack.Pop();

            if (child < node.children.Count)
            {
                stack.Push((node, child + 1));
                stack.Push((node.children[child], 0));
            }
            else
            {
                result.Add(node.val);
            }
        }

        return result;
    }
}