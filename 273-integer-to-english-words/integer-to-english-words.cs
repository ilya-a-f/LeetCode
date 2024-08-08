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
        var h = n / 100 % 10; // hundreds
        var t = n / 10 % 10;  // tens
        var o = n / 1 % 10;   // ones

        if (h >= 1)
            result.AddRange([digits[h], "Hundred"]);

        if (t >= 2)
            result.Add(tens[t]);

        if (t == 1)
            result.Add(teens[o]);

        if (t != 1 && o != 0)
            result.Add(digits[o]);

        if (n != 0 && ranks[r] != null)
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