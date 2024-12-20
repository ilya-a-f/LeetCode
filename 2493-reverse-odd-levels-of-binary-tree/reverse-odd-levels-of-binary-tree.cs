public class Solution
{
    public TreeNode ReverseOddLevels(TreeNode root)
    {
        var level = -1;
        var nodes = new List<TreeNode> { root };

        while (nodes.Any())
        {
            var count = nodes.Count;

            // reverse curr level
            if ((level += 1) % 2 == 1)
            {
                for (var i = 0; i < count / 2; i++)
                {
                    var j = count - i - 1;
                    var temp = nodes[i].val;
                    nodes[i].val = nodes[j].val;
                    nodes[j].val = temp;
                }
            }

            // build next level
            if (nodes.First().left != null)
            {
                for (var i = 0; i < count; i++)
                {
                    nodes.Add(nodes[i].left);
                    nodes.Add(nodes[i].right);
                }
            }

            nodes.RemoveRange(0, count);
        }

        return root;
    }
}