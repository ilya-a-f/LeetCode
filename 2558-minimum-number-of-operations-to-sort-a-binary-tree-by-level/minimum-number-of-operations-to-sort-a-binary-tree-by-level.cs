/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */
public class Solution
{
    public int MinimumOperations(TreeNode root)
    {
        var result = 0;
        var queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        while (queue.Any())
        {
            var count = queue.Count;
            var values = new int[count];

            for (var i = 0; i < count; i++)
            {
                var node = queue.Dequeue();
                values[i] = node.val;

                if (node.left != null)
                    queue.Enqueue(node.left);
                
                if (node.right != null)
                    queue.Enqueue(node.right);
            }

            result += CountSwaps(values);
        }

        return result;
    }

    private int CountSwaps(int[] values)
    {
        var swaps = 0;
        var dict = new Dictionary<int, int>();
        var sorted = values.Order().ToList();
        var visited = new bool[values.Length];

        for (var index = 0; index < values.Length; index++)
            dict[sorted[index]] = index;

        for (var index = 0; index < values.Length; index++)
        {
            visited[index] = true;
            var val = values[index];
            var pos = dict[val];

            while (!visited[pos])
            {
                visited[pos] = true;
                var next = values[pos];
                pos = dict[next];
                swaps += 1;
            }
        }

        return swaps;
    }
}