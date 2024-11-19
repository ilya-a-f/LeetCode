public class Solution
{
    public int CountPrimes(int n)
    {
        var result = 0;
        var bitArray = new BitArray(n);
        bitArray.SetAll(true);

        for (var i = 2; i < n; i++)
        {
            if (bitArray[i] == true)
            {
                result += 1;
                for (var j = i; j < n; j += i)
                    bitArray[j] = false;
            }
        }

        return result;                
    }
}