public class Solution
{
    public string DecodeString(string s)
    {
        var digit = 0;
        var digits = new Stack<int>();
        var letters = new Stack<StringBuilder>();
        letters.Push(new());

        foreach (var c in s)
        {
            switch (c)
            {
                case var d when char.IsDigit(c):
                    digit = digit * 10 + d - '0';
                    break;

                case var l when char.IsLetter(c):
                    letters.Peek().Append(l);
                    break;

                case '[':
                    letters.Push(new());
                    digits.Push(digit);
                    digit = 0;
                    break;

                case ']':
                    var substr = letters.Pop();
                    var peek = letters.Peek();

                    for (var k = digits.Pop(); k > 0; k--)
                        peek.Append(substr);

                    break;
            }
        }

        return letters.Pop().ToString();
    }
}