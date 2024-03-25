public class Solution
{
    public int CountBalls(int lowLimit, int highLimit)
    {
        return Enumerable.Range(lowLimit, highLimit - lowLimit + 1)
            .GroupBy(ball => BoxNumber(ball), (_, g) => g.Count())
            .Max();
    }

    public int BoxNumber(int num)
    {
        var res = 0;

        while (num > 0)
        {
            res += num % 10;
            num /= 10;
        }

        return res;
    }
}