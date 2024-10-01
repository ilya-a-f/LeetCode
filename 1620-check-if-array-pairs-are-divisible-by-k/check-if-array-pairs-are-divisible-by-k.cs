public class Solution
{
    public bool CanArrange(int[] arr, int k)
    {
        var freq = new int[k];

        return 0 == arr.Sum(n =>
        {
            var a = (n % k + k) % k;
            var b = (k - a) % k;

            return freq[b] switch
            {
                0 => freq[a]++ == 0 ? +1 : 0,
                _ => --freq[b] == 0 ? -1 : 0,
            };
        });
    }
}