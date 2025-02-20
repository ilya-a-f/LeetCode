public class Solution
{
    const int MaxSize = 6;

    public IList<int> LexicalOrder(int n)
    {
        var result = new List<int>();
        Dfs(0);

        return result;

        void Dfs(int val)
        {
            for (var i = 0; i <= 9; i++)
            {
                if (val == 0 && i == 0)
                    continue;
                
                var next = val * 10 + i;
                if (next <= n)
                {
                    result.Add(next);
                    Dfs(next);
                }
            }
        }
    }
}