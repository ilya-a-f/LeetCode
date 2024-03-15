public class Solution
{
    public IList<int> SelfDividingNumbers(int left, int right) =>
    (
        from num in Enumerable.Range(left, right - left + 1)
        let digits =
            from n in Enumerable.Range(0, (int)Math.Log10(num) + 1)
            select (num / ((int)Math.Pow(10, n))) % 10
        where digits.All(d => d != 0 && num % d == 0)
        select num
    ).ToList();
}