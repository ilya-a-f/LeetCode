public class Solution
{
    public string GetDirections(TreeNode root, int startValue, int destValue)
    {
        var buf1 = new StringBuilder();
        var buf2 = new StringBuilder();
        FindDirections(buf1, root, startValue);
        FindDirections(buf2, root, destValue);

        var prefix = CommonPrefix(buf1, buf2);
        var dir1 = buf1.ToString()[prefix..];
        var dir2 = buf2.ToString()[prefix..];
        return new string('U', dir1.Length) + new string(dir2);

        int CommonPrefix(StringBuilder buf1, StringBuilder buf2)
        {
            var length = 0;

            while (length < buf1.Length && length < buf2.Length
                && buf1[length] == buf2[length])
                length += 1;

            return length;
        }

        bool FindDirections(StringBuilder buffer, TreeNode node, int value)
        {
            if (node == null)
                return false;
            
            if (node.val == value)
                return true;
            
            buffer.Append('L');
            if (FindDirections(buffer, node.left, value))
                return true;
            else
                buffer.Length -= 1;
            
            buffer.Append('R');
            if (FindDirections(buffer, node.right, value))
                return true;
            else
                buffer.Length -= 1;
            
            return false;
        }
    }
}

            