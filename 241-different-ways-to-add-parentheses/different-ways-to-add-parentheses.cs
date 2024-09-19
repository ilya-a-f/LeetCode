public class Solution
{
    public IList<int> DiffWaysToCompute(ReadOnlySpan<char> expression)
    {
        if (int.TryParse(expression, out var num))
            return [num];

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

        return result;
    }
}