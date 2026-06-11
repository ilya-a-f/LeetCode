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
            if (unfairness >= result)
                return;

            if (cookie == cookies.Length)
            {
                result = Math.Min(result, unfairness);
                return;
            }

            for (var i = 0; i < k; i++)
            {
                kids[i] += cookies[cookie];
                var max = Math.Max(unfairness, kids[i]);
                Search(cookie + 1, max);
                kids[i] -= cookies[cookie];

                if (kids[i] == 0)
                    break;
            }
        }
    }
}