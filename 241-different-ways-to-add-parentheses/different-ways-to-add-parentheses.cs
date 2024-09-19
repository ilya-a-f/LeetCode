public class Solution
{
    public IList<int> DiffWaysToCompute(ReadOnlySpan<char> expression)
    {
        var result = new List<int>();

        for (var i = 0; i < expression.Length; i++)
        {
            if (!char.IsDigit(expression[i]))
            {
                var res1 = DiffWaysToCompute(expression.Slice(0, i));
                var res2 = DiffWaysToCompute(expression.Slice(i + 1));

                foreach (var op1 in res1)
                foreach (var op2 in res2)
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