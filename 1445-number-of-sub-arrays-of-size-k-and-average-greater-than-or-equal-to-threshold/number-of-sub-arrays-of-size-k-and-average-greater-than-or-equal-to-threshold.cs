public class Solution
{
    public int NumOfSubarrays(int[] arr, int k, int threshold)
    {
        var result = 0;
        threshold *= k;

        for (int i = 0, sum = 0; i < arr.Length; i++)
        {
            sum += arr[i];

            if (i >= k)
                sum -= arr[i - k];

            if (i >= k - 1 && sum >= threshold)
                result += 1;
        }

        return result;
    }
}