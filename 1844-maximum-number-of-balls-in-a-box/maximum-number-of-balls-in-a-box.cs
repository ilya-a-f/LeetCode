public class Solution
{
    public int CountBalls(int lowLimit, int highLimit) =>
    (
        from ball in Enumerable.Range(lowLimit, highLimit - lowLimit + 1)
        group ball by BoxNumber(ball) into gr
        select gr.Count()
    ).Max();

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