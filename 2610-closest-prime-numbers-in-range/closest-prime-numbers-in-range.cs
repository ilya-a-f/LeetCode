public class Solution
{
    public int[] ClosestPrimes(int left, int right)
    {
        int? num1 = null;
        int? num2 = null;
        int? prev = null;

        var isPrime = new BitArray(right + 1, true);
        isPrime[0] = false;
        isPrime[1] = false;

        for (var i = 2; i <= right; i++)
        {
            if (isPrime[i] == false)
                continue;
            
            for (var j = 1l * i * i; j <= right; j += i)
                isPrime[(int)j] = false;
            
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