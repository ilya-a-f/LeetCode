public class Solution
{
    public int MaximumGain(string s, int x, int y)
    {
        var result = 0;

        if (x > y)
        {
            s = Remove(x, 'a', 'b');
            s = Remove(y, 'b', 'a');
        }
        else
        {
            s = Remove(y, 'b', 'a');
            s = Remove(x, 'a', 'b');
        }

        return result;

        string Remove(int points, char c1, char c2)
        {
            var stack = new Stack<char>();

            foreach (var c in s)
            {
                stack.TryPeek(out var p);

                if (p == c1 && c == c2)
                {
                    result += points;
                    stack.Pop();
                }
                else
                {
                    stack.Push(c);
                }
            }

            return string.Concat(stack.Reverse());
        }
    }
}