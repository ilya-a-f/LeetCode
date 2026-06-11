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

            for (var i = 0; i < Math.Min(k, cookie + 1); i++)
            {
                kids[i] += cookies[cookie];
                var max = Math.Max(unfairness, kids[i]);
                Search(cookie + 1, max);
                kids[i] -= cookies[cookie];

                //if (kids[i] == 0)
                    //return;
            }
        }
    }
}