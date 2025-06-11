public class Solution
{
    public int FindKthNumber(int n, int k)
    {
        var path_n = n.ToString();
        var result = null as string;
        var height = (int)Math.Log10(n) + 1;

        for (var i = '1'; i <= '9' && result == null; i++)
            Dfs(i.ToString());

        return int.Parse(result);

        void Dfs(string path)
        {
            if (TrySkipSubtree(path))
                return;

            Console.WriteLine(path);

            if (--k == 0)
            {
                result = path;
                return;
            }

            for (var i = '0'; i <= '9' && result == null; i++)
                Dfs(path + i);
        }

        bool TrySkipSubtree(string path)
        {
            if (path_n.StartsWith(path))
                return false;

            var height = path_n.Length - path.Length +
                (string.CompareOrdinal(path, path_n) < 0 ? 1 : 0);
            var canSkip = ((int)Math.Pow(10, height) - 1) / 9;

            if (k <= canSkip)
                return false;

            k -= canSkip;
            return true;
        }
    }
}