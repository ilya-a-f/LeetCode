public class Solution
{
    public string RobotWithString(string s)
    {
        var chr = 'a';
        var freq = new int['z' + 1];
        var stack = new Stack<char>();
        var result = new StringBuilder(s.Length);

        foreach (var c in s)
        {
            freq[c] += 1;
        }

        foreach (var c in s)
        {
            freq[c] -= 1;
            stack.Push(c);

            while (chr <= 'z' && freq[chr] == 0)
                chr++;

            while (stack.TryPeek(out var peek) && peek <= chr)
                result.Append(stack.Pop());
        }

        return result.ToString();
    }
}