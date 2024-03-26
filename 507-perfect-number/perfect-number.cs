public class Solution
{
    public bool CheckPerfectNumber(int num) => num != 1 &&
        num == 1 + Enumerable.Range(2, num)
            .TakeWhile(i => i * i <= num)
            .Sum(i => int.DivRem(num, i) switch
            {
                (var d, 0) when d != i => i + d,
                (var d, 0) when d == i => i,
                _ => 0,
            });
}