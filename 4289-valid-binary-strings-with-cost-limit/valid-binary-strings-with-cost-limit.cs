public class Solution
{
    public IList<string> GenerateValidStrings(int n, int k)
    {
        var buffer = new char[n];
        var result = new List<string>();
        Generate(index: 0, cost: 0, prevOne: false);
        return result;

        void Generate(int index, int cost, bool prevOne)
        {
            if (cost > k)
                return;

            if (index == n)
            {
                result.Add(new string(buffer));
                return;
            }

            buffer[index] = '0';
            Generate(index + 1, cost, prevOne: false);

            if (!prevOne)
            {
                buffer[index] = '1';
                Generate(index + 1, cost + index, prevOne: true);
            }
        }
    }
}