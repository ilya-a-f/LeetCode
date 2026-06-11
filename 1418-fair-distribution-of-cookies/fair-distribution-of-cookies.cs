public class Solution
{
    public int DistributeCookies(int[] cookies, int k)
    {
        var kids = new int[k];
        var result = int.MaxValue;
        Search(cookie: 0, unfairness: 0);
        return result;

        void Search(int cookie, int unfairness)
        {
            if (cookie == cookies.Length)
            {
                result = Math.Min(result, unfairness);
                return;
            }

            if (unfairness >= result)
                return;

            var upto = Math.Min(k, cookie + 1);

            for (var i = 0; i < upto; i++)
            {
                kids[i] += cookies[cookie];
                var max = Math.Max(unfairness, kids[i]);
                Search(cookie + 1, max);
                kids[i] -= cookies[cookie];
            }
        }
    }
}