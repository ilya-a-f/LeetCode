public class Solution
{
    public int CountPrimes(int n)
    {
        var count = 0;
        var array = new BitArray(n);
        var limit = (int)Math.Sqrt(n);

        for (var i = 2; i < n; i++)
        {
            if (array[i] == false)
            {
                count += 1;

                if (1L * i * i < n)
                {
                    for (var j = i * i; j < n; j += i)
                        array[j] = true;
                }
            }
        }

        return count;
    }
}