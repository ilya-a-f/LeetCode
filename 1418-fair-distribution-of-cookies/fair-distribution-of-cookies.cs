public class Solution
{
    public int DistributeCookies(int[] cookies, int k)
    {
        //Array.Sort(cookies);
        //Array.Reverse(cookies);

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
                var uf = Math.Max(unfairness, kids[i] + cookies[cookie]);
                if (uf > result)
                    continue;

                kids[i] += cookies[cookie];                
                Search(cookie + 1, uf);
                kids[i] -= cookies[cookie];

                if (kids[i] == 0)
                    break;
            }
        }
    }
}