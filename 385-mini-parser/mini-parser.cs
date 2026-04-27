public class Solution
{
    public NestedInteger Deserialize(string s)
    {
        var stack = new Stack<NestedInteger>();
        stack.Push(new());
        var sign = 0;

        for (var i = 0; i < s.Length; i++)
        {
            switch (s[i])
            {
                case '[':
                    var list = new NestedInteger();
                    stack.Peek().Add(list);
                    stack.Push(list);
                    break;

                case ']':
                    var pop = stack.Pop();

                    break;

                case ',':
                    break;

                case '-':
                    sign = -1;
                    break;

                case var d when char.IsDigit(d):
                    var value = s[i] - '0';

                    while (i + 1 < s.Length && char.IsDigit(s[i + 1]))
                        value = value * 10 + s[++i] - '0';

                    value = int.CopySign(value, sign);
                    var integer = new NestedInteger(value);
                    stack.Peek().Add(integer);
                    sign = 0;
                    break;
            }
        }

        return stack.Pop().GetList().First();
    }
}