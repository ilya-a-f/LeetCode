public class Solution
{
    public int MaximumGain(string s, int x, int y)
    {
        var chars = s.ToList();

        if (x > y)
            return Remove(x, "ab") + Remove(y, "ba");
        else
            return Remove(y, "ba") + Remove(x, "ab");

        int Remove(int points, string pattern)
        {
            var total = 0;
            var stack = new List<char>();

            foreach (var c in chars)
            {
                var p = stack.Count > 0 ? stack[^1] : '\0';

                if (p == pattern[0] && c == pattern[1])
                {
                    stack.RemoveAt(stack.Count - 1);
                    total += points;
                }
                else
                {
                    stack.Add(c);
                }
            }

            chars = stack;
            return total;
        }
    }
}