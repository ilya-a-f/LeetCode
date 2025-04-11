public class Solution
{
    public int TotalNumbers(int[] digits)
    {
        var freq = new int[10];
        foreach (var digit in digits)
            freq[digit] += 1;

        var result = 0;
        Search(number: 0);
        return result;

        void Search(int number)
        {
            if (number >= 100)
            {
                result += int.IsEvenInteger(number) ? 1 : 0;
                return;
            }

            // no leading zeros
            var first = number == 0 ? 1 : 0;

            for (var digit = first; digit <= 9; digit++)
            {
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