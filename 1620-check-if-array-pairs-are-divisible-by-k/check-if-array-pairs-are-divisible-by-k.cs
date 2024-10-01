public class Solution
{
    public bool CanArrange(int[] arr, int k)
    {
        var count = 0;
        var freq = new int[k];

        foreach (var n in arr)
        {
            var a = (n % k + k) % k;
            var b = (k - a) % k;

            if (freq[b] > 0)
                count -= (--freq[b] == 0 ? 1 : 0);
            else
                count += (freq[a]++ == 0 ? 1 : 0);
        }

        return count == 0;
    }
}