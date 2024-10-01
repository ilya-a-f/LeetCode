public class Solution
{
    public bool CanArrange(int[] arr, int k)
    {
        var freq = new int[k];

        foreach (var n in arr)
        {
            var a = (n % k + k) % k;
            var b = (k - a) % k;

            if (freq[b] > 0)
                freq[b] -= 1;
            else
                freq[a] += 1;
        }

        foreach (var f in freq)
            if (f != 0)
                return false;

        return freq.All(f => f == 0);
    }
}