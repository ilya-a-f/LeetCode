public class Solution
{
    public IList<int> LexicalOrder(int n)
    {
        var result = new List<int>();
        Dfs(1);
        return result;

        void Dfs(int val)
        {
            if (val <= n)
            {
                result.Add(val);
            
                Dfs(val * 10);
                if (val % 10 != 9)
                    Dfs(val + 1);
            }
        }
    }
}