public class Solution
{
    public string NumberToWords(int num)
    {
        if (num == 0)
            return digits[0];

        var result = new List<string>();
        for (var r = ranks.Count - 1; r >= 0; r--)
            RankToWords(num, r, result);

        return string.Join(' ', result);
    }

    private void RankToWords(int num, int r, List<string> result)
    {
        var n = num / (int)Math.Pow(1000, r) % 1000;

        if (n >= 100)
            result.AddRange([digits[n / 100], "Hundred"]);

        if (n % 100 >= 20)
            result.Add(tens[n % 100 / 10]);

        if (n % 100 >= 10 && n % 100 < 20)
            result.Add(teens[n % 100 % 10]);

        if (n % 10 > 0 && n % 100 / 10 != 1)
            result.Add(digits[n % 10]);

        if (n != 0 && !string.IsNullOrEmpty(ranks[r]))
            result.Add(ranks[r]);
    }

    private static readonly IReadOnlyList<string> ranks =
    [
        null, "Thousand", "Million", "Billion",
    ];

    private static readonly IReadOnlyList<string> digits =
    [
        "Zero", "One", "Two", "Three", "Four",
        "Five", "Six", "Seven", "Eight", "Nine",
    ];

    private static readonly IReadOnlyList<string> teens =
    [
        "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen",
        "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen",
    ];

    private static readonly IReadOnlyList<string> tens =
    [
        null, null, "Twenty", "Thirty", "Forty",
        "Fifty", "Sixty", "Seventy", "Eighty", "Ninety",
    ];
}