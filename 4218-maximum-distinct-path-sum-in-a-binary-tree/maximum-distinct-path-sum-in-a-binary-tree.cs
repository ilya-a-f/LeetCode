public class Solution
{
    private class Node
    {
        public List<Node> nodes = new();
        public int val;
        public Node left;
        public Node right;
        public Node parent;
        public Node(TreeNode node, Node parent = null)
        {
            this.val = node.val;
            if (node.left != null) left = new(node.left, this);
            if (node.right != null) right = new(node.right, this);
            this.parent = parent;
        }
    }

    private int res;
    public int MaxSum(TreeNode root)
    {
        res = int.MinValue;
        foreach (var node in ListNodes(new(root))) DFS(node, new(), new(), 0);
        return res;
    }

    private void DFS(Node node, HashSet<Node> visited, HashSet<int> used, int curr)
    {
        if (node == null || visited.Contains(node) || used.Contains(node.val)) return;
        curr += node.val;
        visited.Add(node);
        used.Add(node.val);
        res = Math.Max(curr, res);
        DFS(node.left, visited, used, curr);
        DFS(node.right, visited, used, curr);
        DFS(node.parent, visited, used, curr);
        visited.Remove(node);
        used.Remove(node.val);
    }

    private IEnumerable<Node> ListNodes(Node node)
    {
        if (node == null) yield break;
        yield return node;
        foreach (var child in ListNodes(node.left)) yield return child;
        foreach (var child in ListNodes(node.right)) yield return child;
    }
}