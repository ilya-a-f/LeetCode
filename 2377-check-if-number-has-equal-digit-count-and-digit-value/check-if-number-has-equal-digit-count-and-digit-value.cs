public class Solution
{
    public bool DigitCount(string num) =>
        Enumerable.Range(0, num.Length).All(i =>
            num.Count(d => d == i + '0') == num[i] - '0');
}