public class Solution
{
    public int FindKthNumber(int n, int k)
    {
        var height = (int)Math.Log10(n) + 1;
        var result = int.MinValue;
        var limit = n.ToString();
        var found = false;

        for (var i = '1'; i <= '9' && !found; i++)
            Search($"{i}");

        return result;

        void Search(string path)
        {
            if (TrySkipSubtree(path))
                return;

            if (--k == 0)
            {
                result = int.Parse(path);
                found = true;
                return;
            }

            for (var i = '0'; i <= '9' && !found; i++)
                Search(path + i);
        }

        bool TrySkipSubtree(string path)
        {
            if (limit.StartsWith(path))
                return false;

            var height = limit.Length - path.Length;
            height += string.CompareOrdinal(path, limit) < 0 ? 1 : 0;
            var canSkip = (int)(((Math.Pow(10, height)) - 1) / 9);

            if (k <= canSkip)
                return false;

            k -= canSkip;
            return true;
        }
    }
}