public class Solution
{
    const int MaxSize = 6;

    public IList<int> LexicalOrder(int n)
    {
        var result = new List<int>();
        Generate(0);
        return result;

        void Generate(int i)
        {
            if (i >= 1 && i <= n)
                result.Add(i);

            if (i > n)
                return;

            for (var j = 0; j <= 9; j++)
            {
                if (i == 0 && j == 0)
                    continue;

                Generate(i * 10 + j); 
            }
        }

        return result;
    }
}