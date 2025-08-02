public class Solution
{
    public IList<IList<int>> VerticalOrder(TreeNode root)
    {
        var negColumns = new List<IList<int>>();
        var posColumns = new List<IList<int>>();
        var queue = new Queue<(TreeNode, int)>();
        queue.Enqueue((root, 0));

        while (queue.Any())
        {
            var (node, column) = queue.Dequeue();
            if (node != null)
            {
                var columns = column >= 0 ? posColumns : negColumns;
                var index = column >= 0 ? column : ~column;

                if (columns.Count == index)
                {
                    columns.Add(new List<int>());
                }

                columns[index].Add(node.val);
                queue.Enqueue((node.left, column - 1));
                queue.Enqueue((node.right, column + 1));
            }
        }
        
        var result = negColumns;
        result.Reverse();
        result.AddRange(posColumns);
        return result;
    }
}