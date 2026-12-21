public class Solution
{
    public string RemoveDuplicates(string s, int k)
    {
        var stack = new Stack<int>();
        var result = new StringBuilder();

        for (var i = 0; i < s.Length; i++)
        {
            if (result.Length == 0 || result[^1] != s[i])
                stack.Push(0);

            result.Append(s[i]);
            var count = stack.Pop() + 1;

            if (count == k)
                result.Length -= k;
            else
                stack.Push(count);
        }

        return result.ToString();
    }
}