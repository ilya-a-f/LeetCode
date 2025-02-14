public class Solution
{
    public int NumOfSubarrays(int[] arr)
    {
        var result = 0;
        var even = 1;
        var odd = 0;
        var sum = 0;

        foreach (var num in arr)
        {
            sum += num;
    
            if (int.IsEvenInteger(sum))
            {
                result += odd;
                even += 1;
            }
            else
            {
                result += even;
                odd += 1;
            }

            result %= 1_000_000_007;
        }

        return result;
    }
}