public class Solution
{
    public int NumOfSubarrays(int[] arr)
    {
        var odd = 0;
        var sum = 0;

        foreach (var num in arr)
        {
            sum += num;
            odd += sum % 2;
        }
        

        var even = arr.Length - odd;
        return (int)((1L * even * odd + odd) % 1_000_000_007);
    }
}