public class Solution
{
    public int CountBalls(int lowLimit, int highLimit) =>
    (
        from ball in Enumerable.Range(lowLimit, highLimit - lowLimit + 1)
        let number = ball.ToString().Sum(c => c - '0')
        group ball by number into box
        select box.Count()
    ).Max();
}