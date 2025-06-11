public class Solution
{
    public int FindKthNumber(int n, int k)
    {
        var result = int.MinValue;
        var digits = (int)Math.Log10(n) + 1;
        var nlimit = n.ToString();
        var found = false;

        for (var i = 1; i <= 9 && !found; i++)
            Find(i.ToString(), digits);

        return result;

        void Find(string path, int digits)
        {
            if (!nlimit.StartsWith(path))
            {
                var greater = string.CompareOrdinal(path, nlimit) > 0;
                var canSkip = (int)((Math.Pow(10, digits - (greater ? 1 : 0)) - 1) / 9);

                if (k > canSkip)
                {
                    k -= canSkip;
                    return;
                }
            }
            
            if (--k == 0)
            {
                result = int.Parse(path);
                found = true;
                return;
            }

            for (var i = 0; i <= 9 && !found; i++)
                Find(path + i, digits - 1);
        }
    }
}