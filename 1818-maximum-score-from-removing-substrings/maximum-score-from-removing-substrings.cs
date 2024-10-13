public class Solution
{
    public int MaximumGain(string s, int x, int y)
    {
        var result = 0;

        if (x > y)
        {
            s = Remove(x, "ab");
            s = Remove(y, "ba");
        }
        else
        {
            s = Remove(y, "ba");
            s = Remove(x, "ab");
        }

        return result;

        string Remove(int points, string pattern)
        {
            var stack = new Stack<char>();

            foreach (var c in s)
            {
                stack.TryPeek(out var p);

                if (p == pattern[0] && c == pattern[1])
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