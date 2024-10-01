public class Solution
{
    public bool CanArrange(int[] arr, int k)
    {
        var freq = new int[k];

        Array.ForEach(arr, n =>
        {
            var a = (n % k + k) % k;
            var b = (k - a) % k;

            _ = freq[b] switch
            {
                0 => freq[a]++,
                _ => freq[b]--,
            };
        });

        return freq.Sum() == 0;
    }
}