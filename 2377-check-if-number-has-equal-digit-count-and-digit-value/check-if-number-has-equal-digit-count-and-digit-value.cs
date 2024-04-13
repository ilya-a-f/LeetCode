public class Solution
{
    public bool DigitCount(string num) =>
        Enumerable.Range(0, num.Length).All(i =>
            num.Count(c => c - '0' == i) == num[i] - '0');
}