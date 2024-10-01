public class Solution
{
    public bool CanArrange(int[] arr, int k)
    {
        var freq = new int[k];

        foreach (var n in arr)
        {
            var a = n % k;
            if (a < 0)
                a = (a + k) % k;

            var b = k - a;
            if (b == k)
                b = 0;

            if (freq[b] > 0)
                freq[b] -= 1;
            else
                freq[a] += 1;
        }

        foreach (var f in freq)
            if (f != 0)
                return false;

        return true;
    }
}