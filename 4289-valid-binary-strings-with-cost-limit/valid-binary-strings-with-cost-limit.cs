public class Solution
{
    public IList<string> GenerateValidStrings(int n, int k)
    {
        var buffer = new char[n];
        var result = new List<string>();
        Generate(index: 0, cost: 0);
        return result;

        void Generate(int index, int cost)
        {
            if (cost > k)
                return;

            if (index == n)
            {
                result.Add(new string(buffer));
                return;
            }

            buffer[index] = '0';
            Generate(index + 1, cost);

            if (index == 0 || buffer[index - 1] == '0')
            {
                buffer[index] = '1';
                Generate(index + 1, cost + index);
            }
        }
    }
}