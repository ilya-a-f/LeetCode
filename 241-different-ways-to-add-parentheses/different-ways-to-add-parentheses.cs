public class Solution
{
    Dictionary<string, IList<int>> cache = new();

    public IList<int> DiffWaysToCompute(ReadOnlySpan<char> expression)
    {
        if (cache.TryGetValue(new(expression), out var nums))
            return nums;

        if (int.TryParse(expression, out var num))
            return cache[new(expression)] = [num];

        var result = new List<int>();

        for (var i = 0; i < expression.Length; i++)
        {
            if (!char.IsDigit(expression[i]))
            {
                foreach (var op1 in DiffWaysToCompute(expression.Slice(0, i)))
                foreach (var op2 in DiffWaysToCompute(expression.Slice(i + 1)))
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

        return cache[new(expression)] = result;
    }
}