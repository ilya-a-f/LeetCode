public class Solution
{
    public IList<int> Postorder(Node root)
    {
        if (root == null)
            return [];

        var result = new List<int>();
        var stack = new Stack<(Node node, int child)>();
        stack.Push((root, 0));

        while (stack.TryPop(out var next))
        {
            var (node, child) = next;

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