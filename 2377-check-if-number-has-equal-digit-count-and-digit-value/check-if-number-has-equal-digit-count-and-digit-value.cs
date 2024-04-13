public class Solution
{
    public bool DigitCount(string num) =>
        num.Where((c, i) => num.Count(n => n == i + '0') == c - '0').Count() == num.Length;
}