public class Solution
{
    public int[] ClosestPrimes(int left, int right)
    {
        var arr = new bool[right + 1];
        Array.Fill(arr, true);

        for (var i = 0; i <= right; i++)
        {
            if (i == 0 || i == 1 || arr[i] == false)
            {
                arr[i] = false;
                continue;
            }
            
            for (var j = i + i; j <= right; j += i)
                arr[j] = false;
        }
        
        var num1 = null as int?;
        var num2 = null as int?;
        var prev = null as int?;

        for (var i = left; i <= right; i++)
        {
            if (arr[i])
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