public class Solution
{
    public int DistributeCookies(int[] cookies, int k)
    {
        var result = int.MaxValue;
        var kids = new int[k];
        Search(cookie: 0);
        return result;

        void Search(int cookie)
        {
            if (cookie == cookies.Length)
            {
                var unfairness = kids.Max();
                result = Math.Min(result, unfairness);
                return;
            }

            for (var i = 0; i < k; i++)
            {
                kids[i] += cookies[cookie];
                Search(cookie + 1);
                kids[i] -= cookies[cookie];
            }
        }
    }
}