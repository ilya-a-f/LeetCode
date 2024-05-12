public class Solution
{
    public int[] FindEvenNumbers(int[] digits)
    {
        var result = new List<int>(1000);
        Span<int> freq = stackalloc int[10];

        foreach (var digit in digits)
            freq[digit] += 1;

        for (var n = 100; n <= 999; n += 2)
        {
            var div = n;
            var good = true;
            Span<int> nums = stackalloc int[10];

            while (div > 0 && good)
            {
                (div, var rem) = int.DivRem(div, 10);
                good &= ++nums[rem] <= freq[rem];
            }

            if (good)
                result.Add(n);
        }

        return result.ToArray();
    }
}