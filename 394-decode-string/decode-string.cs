public class Solution
{
    public string DecodeString(string s)
    {
        var digit = 0;
        var stack = new Stack<(int start, int k)>();
        var result = new StringBuilder();

        foreach (var c in s)
        {
            switch (c)
            {
                case var d when char.IsDigit(c):
                    digit = digit * 10 + d - '0';
                    break;

                case var l when char.IsLetter(c):
                    result.Append(l);
                    break;

                case '[':
                    stack.Push((result.Length, digit));
                    digit = 0;
                    break;

                case ']':
                    var (start, k) = stack.Pop();
                    var length = result.Length - start;

                    for (var i = 1; i < k; i++)
                        result.Append(result, start, length);

                    break;
            }
        }

        return result.ToString();
    }
}