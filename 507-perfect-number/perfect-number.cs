public class Solution
{
    public bool CheckPerfectNumber(int num) => num != 1 &&
        num == 1 + Enumerable.Range(2, num)
            .TakeWhile(i => i * i <= num)
            .Sum(i => (num % i == 0) ? (i + ((i * i != num) ? num / i : 0)) : 0);
}