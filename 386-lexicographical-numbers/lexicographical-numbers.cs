public class Solution
{
    const int MaxSize = 6;

    public IList<int> LexicalOrder(int n)
    {
        var result = new List<int>();
        for (var i = 1; i <= 9; i++)
            Dfs(i);

        return result;

        void Dfs(int val)
        {
            if (val <= n)
            {
                result.Add(val);
                for (var i = 0; i <= 9; i++)
                    Dfs(val * 10 + i);
            }
        }
    }
}