public class Solution
{
    public string GetDirections(TreeNode root, int startValue, int destValue)
    {
        var adj = new Dictionary<int, List<(int, char)>>();
        BuildAdjacencyDict(root);

        var result = new StringBuilder();
        var visited = new HashSet<int>();
        visited.Add(startValue);
        FindDirections(startValue);
        return result.ToString();

bool FindDirections(int startNode)
{
    var stack = new Stack<(int node, int idx)>();
    stack.Push((startNode, 0));

    while (stack.Count > 0)
    {
        var (node, idx) = stack.Pop();

        if (node == destValue)
            return true;

        var neighbors = adj[node];
        bool pushed = false;

        for (int i = idx; i < neighbors.Count; i++)
        {
            var (next, dir) = neighbors[i];
            if (visited.Add(next))
            {
                stack.Push((node, i + 1)); // resume from next neighbor on backtrack
                result.Append(dir);
                stack.Push((next, 0));
                pushed = true;
                break;
            }
        }

        if (!pushed && result.Length > 0)
            result.Length -= 1; // backtrack
    }

    return false;
}

        void BuildAdjacencyDict(TreeNode node)
        {
            adj.TryAdd(node.val, new());

            if (node.left != null)
            {
                adj.TryAdd(node.left.val, new());
                adj[node.left.val].Add((node.val, 'U'));
                adj[node.val].Add((node.left.val, 'L'));
                BuildAdjacencyDict(node.left);
            }

            if (node.right != null)
            {
                adj.TryAdd(node.right.val, new());
                adj[node.right.val].Add((node.val, 'U'));
                adj[node.val].Add((node.right.val, 'R'));
                BuildAdjacencyDict(node.right);
            }
        }        
    }
}

            