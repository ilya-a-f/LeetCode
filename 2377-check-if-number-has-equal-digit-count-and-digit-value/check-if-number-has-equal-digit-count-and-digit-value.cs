public class Solution
{
    public bool DigitCount(string num) =>
    (
        from i in Enumerable.Range(0, num.Length)
        let digit = i + '0'
        let count = num[i] - '0'
        select num.Count(n => n == digit) == count
    ).All(p => p);
}