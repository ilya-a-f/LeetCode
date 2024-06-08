public class Solution
{
    public string ClearDigits(string s)
    {
        var stack = new Stack<char>();

        foreach (var c in s)
        {
            if (char.IsDigit(c))
                stack.Pop();
            else
                stack.Push(c);
        }

        return string.Concat(stack.Reverse());
    }
}