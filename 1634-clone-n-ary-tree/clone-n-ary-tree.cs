public class Solution
{
    public Node CloneTree(Node root)
    {
        if (root != null)
        {
            var count = root.children.Count;
            var children = new List<Node>(count);
            foreach (var child in root.children)
            {
                var clone = CloneTree(child);
                children.Add(clone);
            }

            root = new Node(root.val, children);
        }

        return root;
    }
}