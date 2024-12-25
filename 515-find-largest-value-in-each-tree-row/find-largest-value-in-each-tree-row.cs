public class Solution
{
    public IList<int> LargestValues(TreeNode root)
    {
        var result = new List<int>();
        if (root == null)
        {
            return result;
        }

        var nodes = new Queue<TreeNode>();
        nodes.Enqueue(root);

        while (nodes.Any())
        {
            var max = int.MinValue;
            var count = nodes.Count;
            
            for (var i = 0; i < count; i++)
            {
                var node = nodes.Dequeue();
                max = Math.Max(max, node.val);

                if (node.left != null)
                {
                    nodes.Enqueue(node.left);
                }

                if (node.right != null)
                {
                    nodes.Enqueue(node.right);
                }
            }

            result.Add(max);
        }

        return result;        
    }
}