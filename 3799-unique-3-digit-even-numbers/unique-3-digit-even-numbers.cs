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
            if (number >= 100)
            {
                result += int.IsEvenInteger(number) ? 1 : 0;
                return;
            }

            for (var digit = 0; digit < 10; digit++)
            {
                // no leading zeros
                if (number == 0 && digit == 0)
                    continue;

                if (freq[digit] > 0)
                {
                    freq[digit] -= 1;
                    Search(number * 10 + digit);
                    freq[digit] += 1;
                }
            }
        }
    }
}