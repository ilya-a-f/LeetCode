public class Solution
{
    public int[] FindEvenNumbers(int[] digits)
    {
        var result = new List<int>();

        Span<int> freq = stackalloc int[10];
        foreach (var digit in digits)
            freq[digit]++;

        for (var n = 100; n <= 999; n += 2)
        {
            Span<int> arr = stackalloc int[10];
            arr[n / 100 % 10]++;
            arr[n / 10  % 10]++;
            arr[n / 1   % 10]++;

            var good = true;
            for (var i = 0; i < 10; i++)
                good &= arr[i] <= freq[i];

            if (good)
                result.Add(n);
        }

        return result.ToArray();
    }
}