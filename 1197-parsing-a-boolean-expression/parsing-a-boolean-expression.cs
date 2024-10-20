public class Solution
{
    public bool ParseBoolExpr(string expression)
    {
        var values = new Stack<bool>([false]);
        var operations = new Stack<char>(['|']);
        var index = 0;

        while (index < expression.Length)
        {
            //Console.WriteLine("Parsing " + expression[index]);
            switch (expression[index++])
            {
                case '(' or ',':
                    break;

                case ')':
                {
                    operations.Pop();
                    var tf = values.Pop();
                    var pop = values.Pop();
                    tf = operations.Peek() switch
                    {
                        '&' => tf & pop,
                        '|' => tf | pop,
                        '!' => !tf | pop,
                    };
                    values.Push(tf);
                    break;
                }
                
                case var op when op == '&' || op == '|' || op == '!':
                {
                    var value = op == '&';
                    values.Push(value);
                    operations.Push(op);
                    break;
                }

                case var b when b == 't' || b == 'f':
                {
                    var tf = b == 't';
                    var pop = values.Pop();
                    tf = operations.Peek() switch
                    {
                        '&' => tf & pop,
                        '|' => tf | pop,
                        '!' => !tf | pop,
                    };
                    values.Push(tf);
                    break;
                }

                default:
                    throw new Exception("Something went wrong");
            }

            //Console.WriteLine(string.Join(",", values));
            //Console.WriteLine(string.Join(",", operations));
        }

        return values.Pop();
    }
}