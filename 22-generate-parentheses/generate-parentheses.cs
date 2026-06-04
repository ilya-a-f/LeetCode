public class Solution
{
    public IList<string> GenerateParenthesis(int n)
    {
        var buffer = new char[n * 2];
        var result = new List<string>();
        Generate(index: 0, opened: 0, closed: 0);
        return result;

        void Generate(int index, int opened, int closed)
        {
            if (index == buffer.Length)
            {
                result.Add(new string(buffer));
                return;
            }

            if (opened < n)
            {
                buffer[index] = '(';
                Generate(index + 1, opened + 1, closed);
            }

            if (opened - closed > 0)
            {
                buffer[index] = ')';
                Generate(index + 1, opened, closed + 1);
            }
        }
    }
}