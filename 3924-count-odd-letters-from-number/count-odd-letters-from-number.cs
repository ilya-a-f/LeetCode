public class Solution
{
    public int CountOddLetters(int n) =>
        n.ToString().SelectMany(Map).GroupBy(c => c, (_, g) => g.Count()).Count(int.IsOddInteger);

    public IEnumerable<char> Map(char n) => (n - '0') switch
    {
        0 => "zero",
        1 => "one",
        2 => "two",
        3 => "three",
        4 => "four",
        5 => "five",
        6 => "six",
        7 => "seven",
        8 => "eight",
        9 => "nine",
    };
}