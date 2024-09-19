public class Solution
{
    public IList<int> DiffWaysToCompute(string expression)
    {
        var result = new List<int>();

        for (var i = 0; i < expression.Length; i++)
        {
            switch (expression[i])
            {
                case '+':
                    foreach (var op1 in DiffWaysToCompute(expression[..i]))
                    foreach (var op2 in DiffWaysToCompute(expression[(i+1)..]))
                        result.Add(op1 + op2);
                    break;

                case '-':
                    foreach (var op1 in DiffWaysToCompute(expression[..i]))
                    foreach (var op2 in DiffWaysToCompute(expression[(i+1)..]))
                        result.Add(op1 - op2);
                    break;

                case '*':
                    foreach (var op1 in DiffWaysToCompute(expression[..i]))
                    foreach (var op2 in DiffWaysToCompute(expression[(i+1)..]))
                        result.Add(op1 * op2);
                    break;
            }
        }

        if (result.Count == 0)
            result.Add(int.Parse(expression));

        return result;        
    }
}