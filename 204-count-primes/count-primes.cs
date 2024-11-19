public class Solution
{
    public int CountPrimes(int n)
    {
        var count = 0;
        var array = new BitArray(n);

        for (var i = 2; i < n; i++)
        {
            if (array[i] == false)
            {
                count += 1;

                for (var j = i; j < n; j += i)
                    array[j] = true;
            }
        }

        return count;
    }
}