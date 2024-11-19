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

                //if (i <= limit)
                {
                    for (var j = i * i; i <= limit && j < n; j += i)
                        array[j] = true;
                }
            }
        }

        return count;
    }
}