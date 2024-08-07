public class Solution
{
    static readonly IReadOnlyList<string> ranks =
    [
        null, "Thousand", "Million", "Billion",
    ];

    static readonly IReadOnlyList<string> digits =
    [
        "Zero", "One", "Two", "Three", "Four",
        "Five", "Six", "Seven", "Eight", "Nine",
    ];

    static readonly IReadOnlyList<string> teens =
    [
        "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen",
        "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen",
    ];

    static readonly IReadOnlyList<string> tens =
    [
        null, null, "Twenty", "Thirty", "Forty",
        "Fifty", "Sixty", "Seventy", "Eighty", "Ninety",
    ];

    public string NumberToWords(int num)
    {
        if (num == 0)
            return digits[0];

        var result = new List<string>();
        RankToWords(num / 1_000_000_000 % 1_000, ranks[3]);
        RankToWords(num / 1_000_000     % 1_000, ranks[2]);
        RankToWords(num / 1_000         % 1_000, ranks[1]);
        RankToWords(num / 1             % 1_000, ranks[0]);
        return new StringBuilder().AppendJoin(' ', result).ToString();

        void RankToWords(int n, string rank)
        {
            if (n == 0)
                return;

            if (n >= 100)
                result.AddRange([digits[n / 100], "Hundred"]);

            if (n % 100 >= 20)
                result.Add(tens[n % 100 / 10]);

            if (n % 100 >= 10 && n % 100 < 20)
                result.Add(teens[n % 100 % 10]);

            if (n % 10 > 0 && n % 100 / 10 != 1)
                result.Add(digits[n % 10]);

            if (!string.IsNullOrEmpty(rank))
                result.Add(rank);
        }
    }
}