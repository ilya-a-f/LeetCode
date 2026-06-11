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

            for (var i = 0; i < k; i++)
            {
                var curr = kids[i] + cookies[cookie];
                var max = Math.Max(unfairness, curr);
                if (max > result)
                    continue;

                kids[i] += cookies[cookie];
                Search(cookie + 1, max);
                kids[i] -= cookies[cookie];

                //if (kids[i] == 0)
                //    break;
            }
        }
    }
}