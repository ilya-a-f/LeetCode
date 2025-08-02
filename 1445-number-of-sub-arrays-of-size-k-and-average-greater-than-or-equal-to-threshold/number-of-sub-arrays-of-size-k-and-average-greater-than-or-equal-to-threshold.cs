public class Solution
{
    public int NumOfSubarrays(int[] arr, int k, int threshold)
    {
        var sum = 0;
        var result = 0;

        for (var i = 0; i < arr.Length; i++)
        {
            sum += arr[i];

            if (i - k >= 0)
                sum -= arr[i - k];

            if (i + 1 >= k && sum >= threshold * k)
                result += 1;
        }

        return result;
    }
}