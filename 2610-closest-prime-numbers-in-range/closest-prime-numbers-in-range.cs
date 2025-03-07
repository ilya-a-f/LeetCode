public class Solution
{
    public int[] ClosestPrimes(int left, int right)
    {
        var num1 = null as int?;
        var num2 = null as int?;
        var prev = null as int?;

        var isPrime = new BitArray(right + 1, true);
        isPrime[0] = false;
        isPrime[1] = false;

        for (var i = 0; i <= right; i++)
        {
            if (isPrime[i] == false)
                continue;
            
            for (var j = i + i; j <= right; j += i)
                isPrime[j] = false;
            
            if (i >= left)
            {
                if ((i - prev != null && i - prev < num2 - num1) || num2 - num1 == null)
                    (num1, num2) = (prev, i);

                prev = i;
            }

            if (num2 - num1 == 2)
                break;
        }

        return num1.HasValue && num2.HasValue ? [num1.Value, num2.Value] : [-1, -1];
    }
}