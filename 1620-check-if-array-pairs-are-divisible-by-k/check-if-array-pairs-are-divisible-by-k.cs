public class Solution
{
    public bool CanArrange(int[] arr, int k)
    {
        var freq = new int[k];

        foreach (var num in arr)
        {
            var a = (num % k + k) % k;
            var b = (k - a) % k;

            if (freq[b] > 0)
                freq[b] -= 1;
            else
                freq[a] += 1;
        }

        return freq.All(f => f == 0);
    }
}