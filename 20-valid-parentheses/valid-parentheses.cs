public class Solution
{
    public bool IsValid(string s)
    {
        var stack = new Stack<char>();

        foreach (var c in s)
        {
            stack.TryPeek(out var peek);

            switch (c)
            {
                case '(' or '{' or '[':
                    stack.Push(c);
                    break;

                case ')' when peek == '(':
                case '}' when peek == '{':
                case ']' when peek == '[':
                    stack.Pop();
                    break;
                
                default:
                    return false;
            }
        }

        return stack.Count == 0;
    }
}