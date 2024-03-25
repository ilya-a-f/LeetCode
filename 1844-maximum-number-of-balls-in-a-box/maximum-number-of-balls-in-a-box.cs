public class Solution
{
    public int CountBalls(int lowLimit, int highLimit) =>
        Enumerable.Range(lowLimit, highLimit - lowLimit + 1)
            .GroupBy(ball => BoxNumber(ball))
            .Max(box => box.Count());

    public int BoxNumber(int num, int sum = 0) =>
        num == 0 ? sum : BoxNumber(num / 10, sum + num % 10);
}