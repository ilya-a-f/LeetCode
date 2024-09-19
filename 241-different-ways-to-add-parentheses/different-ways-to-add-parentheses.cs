public class Solution
{
    public IList<int> DiffWaysToCompute(ReadOnlySpan<char> expression)
    {
        var result = new List<int>();

        for (var i = 0; i < expression.Length; i++)
        {
            if (expression[i] == '+' ||
                expression[i] == '-' ||
                expression[i] == '*')
            {
                foreach (var op1 in DiffWaysToCompute(expression[..i]))
                foreach (var op2 in DiffWaysToCompute(expression[(i+1)..]))
                {
                    var res = expression[i] switch
                    {
                        '+' => op1 + op2,
                        '-' => op1 - op2,
                        '*' => op1 * op2,
                    };

                    result.Add(res);
                }
            }
        }

        if (result.Count == 0)
            result.Add(int.Parse(expression));

        return result;        
    }
}