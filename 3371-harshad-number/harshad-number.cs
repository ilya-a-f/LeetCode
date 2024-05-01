public class Solution
{
    public int SumOfTheDigitsOfHarshadNumber(int x) =>
        x.ToString().Sum(d => d - '0') switch
        {
            var d when x % d == 0 => d,
            _ => -1,
        };
}