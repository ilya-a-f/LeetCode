public class Solution
{
    public bool CheckEquivalence(Node root1, Node root2)
    {
        var dict = new Dictionary<char, int>();

        foreach (var node in EnumerateNodes(root1))
        {
            if (char.IsLetter(node.val))
            {
                dict.TryAdd(node.val, 0);
                dict[node.val] += 1;
            }
        }

        foreach (var node in EnumerateNodes(root2))
        {
            if (char.IsLetter(node.val))
            {
                dict.TryAdd(node.val, 0);
                if (--dict[node.val] == 0)
                    dict.Remove(node.val);
            }
        }

        return !dict.Any();
        
        IEnumerable<Node> EnumerateNodes(Node root)
        {
            var stack = new Stack<Node>();
            stack.Push(root);

            while (stack.Any())
            {
                var node = stack.Pop();
                yield return node;

                if (node.left != null)
                    stack.Push(node.left);
                
                if (node.right != null)
                    stack.Push(node.right);
            }
        }
    }
}