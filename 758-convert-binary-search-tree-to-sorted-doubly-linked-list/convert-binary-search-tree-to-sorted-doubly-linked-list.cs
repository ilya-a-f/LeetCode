/*
// Definition for a Node.
public class Node {
    public int val;
    public Node left;
    public Node right;

    public Node() {}

    public Node(int _val) {
        val = _val;
        left = null;
        right = null;
    }

    public Node(int _val,Node _left,Node _right) {
        val = _val;
        left = _left;
        right = _right;
    }
}
*/

public class Solution
{
    public Node TreeToDoublyList(Node root)
    {
        if (root == null)
            return null;

        var list = new List<Node>();
        Dfs(root);

        for (var i = 0; i < list.Count; i++)
        {
            var prev = (i - 1 + list.Count) % list.Count;
            var next = (i + 1) % list.Count;
            list[i].left = list[prev];
            list[i].right = list[next];
        }

        return list[0];

        void Dfs(Node node)
        {
            if (node != null)
            {
                Dfs(node.left);
                list.Add(node);
                Dfs(node.right);
            }
        }
    }
}