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
            //Console.WriteLine(c + " -> " + string.Join(", ", letters.Select(l => $"[{l}]")));
            //Console.WriteLine(digit + " => " + string.Join(", ", digits));

            switch (c)
            {
                case var d when char.IsDigit(c):
                    digit = digit * 10 + d - '0';
                    break;
                
                case var l when char.IsLetter(c):
                    letters.Peek().Append(l);
                    break;
                
                case '[':
                    digits.Push(digit);
                    letters.Push(new());
                    digit = 0;
                    break;
                
                case ']':
                    var str = letters.Pop();
                    var buf = letters.Peek();
                    buf.Insert(buf.Length, str.ToString(), digits.Pop());
                    break;
            }
        }

        return letters.Pop().ToString();
    }
}