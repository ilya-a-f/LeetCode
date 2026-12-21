public class Solution
{
    public string RemoveDuplicates(string s, int k)
    {
        var stack = new List<(char Char, int Count)>();

        for (var i = 0; i < s.Length; i++)
        {
            if (stack.Count == 0 || stack[^1].Char != s[i])
                stack.Add((s[i], 0));

            var count = stack[^1].Count + 1;
            stack[^1] = stack[^1] with { Count = count };

            if (stack[^1].Count == k)
                stack.RemoveAt(stack.Count - 1);
        }

        var result = new StringBuilder();

        foreach (var (c, n) in stack)
            result.Append(c, n);

        return result.ToString();
    }
}