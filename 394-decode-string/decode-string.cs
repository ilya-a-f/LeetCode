public class Solution
{
    public string DecodeString(string s)
    {
        var digit = 0;
        var digits = new Stack<int>();
        var letters = new Stack<List<char>>();
        letters.Push(new());

        foreach (var c in s)
        {
            switch (c)
            {
                case var d when char.IsDigit(c):
                    digit = digit * 10 + d - '0';
                    break;

                case var l when char.IsLetter(c):
                    letters.Peek().Add(l);
                    break;

                case '[':
                    letters.Push(new());
                    digits.Push(digit);
                    digit = 0;
                    break;

                case ']':
                    var str = letters.Pop();
                    for (var k = digits.Pop(); k > 0; k--)
                        letters.Peek().AddRange(str);

                    break;
            }
        }

        return string.Concat(letters.Pop());
    }
}