public class Solution
{
    public int DistributeCookies(int[] cookies, int k)
    {
        var kids = new int[k];
        var result = int.MaxValue;
        Search(cookie: 0);
        return result;

        void Search(int cookie)
        {
            if (cookie == cookies.Length)
            {
                result = Math.Min(result, kids.Max());
                return;
            }

            for (var i = 0; i < k; i++)
            {
                if (kids[i] + cookies[cookie] > result)
                    continue;

                kids[i] += cookies[cookie];             
                Search(cookie + 1);
                kids[i] -= cookies[cookie];

                if (kids[i] == 0)
                    break;
            }
        }
    }
}