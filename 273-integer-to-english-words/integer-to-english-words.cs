public class Solution
{
    Dictionary<int, string> rank = new()
    {
        [1] = "Thousand",
        [2] = "Million",
        [3] = "Billion",
    };

    Dictionary<int, string> digits = new()
    {
        [1] = "One",
        [2] = "Two",
        [3] = "Three",
        [4] = "Four",
        [5] = "Five",
        [6] = "Six",
        [7] = "Seven",
        [8] = "Eight",
        [9] = "Nine",
    };

    Dictionary<int, string> teens = new()
    {
        [0] = "Ten",
        [1] = "Eleven",
        [2] = "Twelve",
        [3] = "Thirteen",
        [4] = "Fourteen",
        [5] = "Fifteen",
        [6] = "Sixteen",
        [7] = "Seventeen",
        [8] = "Eighteen",
        [9] = "Nineteen",
    };

    Dictionary<int, string> tens = new()
    {
        [2] = "Twenty",
        [3] = "Thirty",
        [4] = "Forty",
        [5] = "Fifty",
        [6] = "Sixty",
        [7] = "Seventy",
        [8] = "Eighty",
        [9] = "Ninety",
    };

    public string NumberToWords(int num)
    {
        if (num == 0)
            return "Zero";

        var result = new List<string>();

        for (var i = 3; i >= 0; i--)
        {
            var n = (num / (int)Math.Pow(1000, i)) % 1000;

            if (n >= 100)
            {
                result.AddRange([digits[n / 100], "Hundred"]);
            }
                
            if (n % 100 >= 20)
            {
                result.Add(tens[n % 100 / 10]);
            }

            if (n % 100 >= 10 && n % 100 < 20)
            {
                result.Add(teens[n % 100 % 10]);
            }

            if (n % 10 > 0 && n % 100 / 10 != 1)
            {
                result.Add(digits[n % 10]);
            }

            if (n != 0 && i != 0)
                result.Add(rank[i]);
        }

        return string.Join(" ", result);
    }
}