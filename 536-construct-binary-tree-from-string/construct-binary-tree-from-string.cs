public class Solution
{
    public TreeNode Str2tree(string s)
    {
        if (string.IsNullOrEmpty(s))
            return null;

        var i = 0;
        return Parse(s, ref i);

        static TreeNode Parse(string s, ref int i)
        {
            var node = new TreeNode();
            var sign = +1;
            var value = 0;

            for (; i < s.Length; i++)
            {
                switch (s[i])
                {
                    case '-':
                        sign = -1;
                        break;
                
                    case '(':
                        ref var child = ref node.left == null ?
                            ref node.left : ref node.right;

                        i++;
                        child = Parse(s, ref i);
                        break;

                    case ')':
                        node.val = sign * value;
                        return node;

                    case var d:
                        value = value * 10 + d - '0';
                        break;
                }
            }

            node.val = sign * value;
            return node;
        }
    }
}