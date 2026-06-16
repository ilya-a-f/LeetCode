public class Solution
{
    public string ProcessStr(string s)
    {
        var result = string.Empty;

        foreach (var c in s)
        {
            switch (c)
            {
                case '*' when result.Length > 0:
                    result = result[..^1];
                    break;

                case '#':
                    result += result;
                    break;

                case '%':
                    var buffer = result.ToCharArray();
                    Array.Reverse(buffer);
                    result = new string(buffer);
                    break;

                case var _ when char.IsLetter(c):
                    result += c;
                    break;
            }
        }

        return result;
    }
}