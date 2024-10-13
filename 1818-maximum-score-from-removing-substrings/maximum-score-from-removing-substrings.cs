public class Solution
{
    public int MaximumGain(string s, int x, int y)
    {
        var chars = s.ToList();

        if (x > y)
            return Remove("ab", x) + Remove("ba", y);
        else
            return Remove("ba", y) + Remove("ab", x);

        int Remove(string pattern, int points)
        {
            var total = 0;
            var stack = new List<char>();

            foreach (var c in chars)
            {
                var p = stack.Count > 0 ? stack[^1] : '\0';

                if (p == pattern[0] && c == pattern[1])
                {
                    System.Runtime.InteropServices.CollectionsMarshal.SetCount(
                        stack, stack.Count - 1);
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