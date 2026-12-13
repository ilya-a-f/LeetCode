public class Solution
{
    public int FindClosestLeaf(TreeNode root, int k)
    {
        var adjDict = new Dictionary<int, List<int>>();
        var leaves = new HashSet<int>();
        BuildGraph(root, null);

        var visited = new HashSet<int>();
        var queue = new Queue<int>();
        queue.Enqueue(k);
        visited.Add(k);

        while (queue.Any())
        {
            var curr = queue.Dequeue();
            if (leaves.Contains(curr))
            {
                return curr;
            }

            foreach (var next in adjDict[curr])
            {
                if (visited.Add(next))
                {
                    queue.Enqueue(next);
                }
            }
        }

        throw new Exception("Unreachable code");

        void BuildGraph(TreeNode node, TreeNode parent)
        {
            if (node != null)
            {
                adjDict[node.val] = new();

                if (parent != null)
                {
                    adjDict[node.val].Add(parent.val);
                    adjDict[parent.val].Add(node.val);
                }

                if (node.left == null && node.right == null)
                {
                    leaves.Add(node.val);
                }

                BuildGraph(node.left, node);
                BuildGraph(node.right, node);
            }
        }
    }
}