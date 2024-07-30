public class Solution
{
    public string DecodeString(string s)
    {
        var digit = 0;
        var result = new StringBuilder();
        var indexes = new Stack<(int k, int i)>();

        foreach (var c in s)
        {
            //Console.WriteLine(c + " before " + result.ToString());

            switch (c)
            {
                case var d when char.IsDigit(c):
                    digit = digit * 10 + d - '0';
                    break;

                case var l when char.IsLetter(c):
                    result.Append(l);
                    break;

                case '[':
                    indexes.Push((digit, result.Length));
                    digit = 0;
                    break;

                case ']':
                    var (k, i) = indexes.Pop();
                    var count = result.Length - i;
                    for (var n = 1; n < k; n++)
                        result.Append(result, i, count);

                    break;
            }

            //Console.WriteLine(c + " after " + result.ToString());
            //Console.WriteLine(string.Join(", ", indexes));
        }

        return result.ToString();
    }
}