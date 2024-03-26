public class Solution
{
    public bool CheckPerfectNumber(int num) => num != 1 && num ==
        Enumerable.Range(1, num)
            .TakeWhile(i => i * i <= num)
            .Sum(i => int.DivRem(num, i) switch
            {
                (var d, 0) when i == 1 => 1,
                (var d, 0) when d == i => i,
                (var d, 0) when d != i => i + d,
                _ => 0,
            });
}