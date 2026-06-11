public class Solution
{
    public int DistributeCookies(int[] cookies, int k)
    {
        Array.Sort(cookies, (a, b) => b - a);                  // Direction 1
        var floor = (cookies.Sum() + k - 1) / k;               // Direction 2: ceil(total/k)
        var kids = new int[k];
        var result = int.MaxValue;
        Search(cookie: 0, unfairness: 0, activeKids: 0);
        return result;

        void Search(int cookie, int unfairness, int activeKids)
        {
            if (cookie == cookies.Length)
            {
                result = Math.Min(result, unfairness);
                return;
            }

            if (unfairness >= result || result == floor)        // Direction 2: optimal found
                return;

            if (cookies.Length - cookie < k - activeKids)      // Direction 3: feasibility
                return;

            for (var i = 0; i < k; i++)
            {
                var isNewKid = kids[i] == 0;
                kids[i] += cookies[cookie];
                var max = Math.Max(unfairness, kids[i]);
                Search(cookie + 1, max, activeKids + (isNewKid ? 1 : 0));
                kids[i] -= cookies[cookie];

                if (kids[i] == 0)
                    return;
            }
        }
    }
}