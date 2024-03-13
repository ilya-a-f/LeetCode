public class Solution
{
    public int TotalMoney(int n) =>
        Enumerable.Range(0, n).Aggregate(0, (acc, i) => acc + 1 + i / 7 + i % 7);
}