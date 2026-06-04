public class Solution
{
    public IList<string> GenerateParenthesis(int n)
    {
        var buffer = new char[n * 2];
        var result = new List<string>();
        Generate(index: 0, open: 0, close: 0);
        return result;

        void Generate(int index, int open, int close)
        {
            if (index == buffer.Length)
            {
                result.Add(new string(buffer));
                return;
            }

            if (open < n)
            {
                buffer[index] = '(';
                Generate(index + 1, open + 1, close);
            }

            if (open - close > 0)
            {
                buffer[index] = ')';
                Generate(index + 1, open, close + 1);
            }
        }
    }
}