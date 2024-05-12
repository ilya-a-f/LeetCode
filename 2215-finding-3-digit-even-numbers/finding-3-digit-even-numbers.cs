public class Solution
{
    public int[] FindEvenNumbers(int[] digits)
    {
        var result = new List<int>(1000);

        Span<int> freq = stackalloc int[10];
        foreach (var digit in digits)
            ++freq[digit];

        for (var n = 100; n <= 999; n += 2)
        {
            Span<int> nums = stackalloc int[10];

            ++nums[n / 100 % 10];
            ++nums[n / 10  % 10];
            ++nums[n / 1   % 10];

            var good = true;
            for (var i = 0; i < 10 && good; ++i)
                good &= nums[i] <= freq[i];

            if (good)
                result.Add(n);
        }

        return result.ToArray();
    }
}