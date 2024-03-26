public class Solution
{
    public bool CheckPerfectNumber(int num) => num != 1 && num ==
        1 + Enumerable.Range(2, num)
            .TakeWhile(i => i * i <= num)
            .Sum(i =>
            {
                // Console.WriteLine($"i-{i}, {num % i == 0}", i + num / i);

                return  (num % i == 0) ? (i + num / i) : 0;
            });
}