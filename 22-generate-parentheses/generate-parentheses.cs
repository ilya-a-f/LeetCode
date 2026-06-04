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
            if (index == buffer.Length)
            {
                if (balance == 0)
                    result.Add(new string(buffer));

                return;
            }

            if (balance < n)
            {
                buffer[index] = '(';
                Generate(index + 1, balance + 1);
            }

            if (balance > 0)
            {
                buffer[index] = ')';
                Generate(index + 1, balance - 1);
            }
        }
    }
}