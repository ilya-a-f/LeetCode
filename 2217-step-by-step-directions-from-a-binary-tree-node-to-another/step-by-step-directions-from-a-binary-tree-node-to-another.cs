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

        bool FindDirections(int node)
        {
            if (node == destValue)
                return true;

            foreach (var (next, dir) in adj[node])
            {
                if (visited.Add(next))
                {
                    result.Append(dir);

                    if (FindDirections(next))
                        return true;

                    result.Length -= 1;
                }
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

            