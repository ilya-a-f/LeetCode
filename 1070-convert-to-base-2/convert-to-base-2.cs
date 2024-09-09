public class Solution
{
    public string BaseNeg2(int n)
    {
        string result = null;

        while (n != 0)
        {
            (n, var rem) = int.DivRem(n, -2);

            if (rem < 0)
            {
                n   += 1;
                rem += 2;
            }

            result = rem + result;
        }

        return result ?? "0";
    }
}