public class Solution
{
    public string DecodeString(string s)
    {
        var digit = 0;
        var digits = new Stack<int>();
        var letters = new Stack<string>();
        letters.Push(string.Empty);

        foreach (var c in s)
        {
            switch (c)
            {
                case var d when char.IsDigit(c):
                    digit = digit * 10 + d - '0';
                    break;

                case var l when char.IsLetter(c):
                    letters.Push(letters.Pop() + l);
                    break;

                case '[':
                    letters.Push(string.Empty);
                    digits.Push(digit);
                    digit = 0;
                    break;

                case ']':
                    var str = letters.Pop();
                    var buf = new StringBuilder(letters.Pop());

                    for (var k = digits.Pop(); k > 0; k--)
                        buf.Append(str);

                    letters.Push(buf.ToString());
                    break;
            }
        }

        return string.Concat(letters.Pop());
    }
}