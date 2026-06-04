public class Solution
{
    public IList<string> GenerateParenthesis(int n)
    {
        var result = new List<string>();
        var buffer = new char[n * 2];
        Generate(index: 0, balance: 0);
        return result;

        void Generate(int index, int balance)
        {
            if (balance < 0)
                return;

            if (index == buffer.Length && balance == 0)
            {
                var str = new string(buffer);
                result.Add(str);
            }

            if (index == buffer.Length)
                return;

            buffer[index] = '(';
            Generate(index + 1, balance + 1);
            buffer[index] = ')';
            Generate(index + 1, balance - 1);
        }
    }
}