public class Solution
{
    public int DistributeCookies(int[] cookies, int k)
    {
        var result = int.MaxValue;
        var kids = new int[k];
        Search(cookie: 0, unfairness: 0);
        return result;

        void Search(int cookie, int unfairness)
        {
            if (cookie == cookies.Length)
            {
                result = Math.Min(result, unfairness);
                return;
            }

            for (var i = 0; i < k; i++)
            {
                kids[i] += cookies[cookie];
                var uf = Math.Max(unfairness, kids[i]);
                Search(cookie + 1, uf);
                kids[i] -= cookies[cookie];
            }
        }
    }
}