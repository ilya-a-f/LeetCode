public class Solution
{
    public bool CanArrange(int[] arr, int k)
    {
        Span<int> freq = new int[k];

        foreach (var n in arr)
        {
            var a = (n % k + k) % k;
            var b = (k - a) % k;

            if (freq[b] != 0)
                freq[b] -= 1;
            else
                freq[a] += 1;
        }

        return freq.IndexOfAnyExcept(0) == -1;
    }
}