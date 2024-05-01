public class Solution
{
    public int SumOfTheDigitsOfHarshadNumber(int x) =>
        x.ToString().Sum(d => d - '0') switch
        {
            var s when x % s == 0 => s,
            _ => -1,
        };
}