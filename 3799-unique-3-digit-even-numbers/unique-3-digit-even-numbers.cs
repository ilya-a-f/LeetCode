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

            for (var i = 0; i < 10; i++)
            {
                if (number == 0 && i == 0)
                    continue;

                if (prev != i && freq[i] > 0)
                {
                    prev = i;
                    freq[i] -= 1;
                    Search(number * 10 + i);
                    freq[i] += 1;
                }
            }
        }
    }
}