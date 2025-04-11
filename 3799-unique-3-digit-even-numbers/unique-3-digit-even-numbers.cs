public class Solution
{
    public int TotalNumbers(int[] digits)
    {
        var result = 0;
        var freq = new int[10];

        foreach (var digit in digits)
            freq[digit] += 1;

        Search(number: 0);
        return result;

        void Search(int number)
        {
            if (100 <= number && number <= 999)
            {
                result += 1 - number & 1;
                return;
            }

            int? prev = null;

            for (var digit = 0; digit < 10; digit++)
            {
                // no leading zeros
                if (number == 0 && digit == 0)
                    continue;

                if (prev != digit && freq[digit] > 0)
                {
                    freq[digit] -= 1;
                    Search(number * 10 + digit);
                    freq[digit] += 1;
                    prev = digit;
                }
            }
        }
    }
}