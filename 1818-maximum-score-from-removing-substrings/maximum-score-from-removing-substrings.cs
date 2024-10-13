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
            var stack = new List<char>();

            foreach (var c in s)
            {
                var p = stack.Count > 0 ? stack[^1] : '\0';

                if (p == pattern[0] && c == pattern[1])
                {
                    stack.RemoveAt(stack.Count - 1);
                    result += points;
                }
                else
                {
                    stack.Add(c);
                }
            }

            return string.Concat(stack);
        }
    }
}