public class Solution
{
    public int CountBalls(int lowLimit, int highLimit) =>
    (
        from ball in Enumerable.Range(lowLimit, highLimit - lowLimit + 1)
        let n = (int)Math.Log10(ball) + 1
        let number =
            from i in Enumerable.Range(0, n)
            select ball / (int)Math.Pow(10, i) % 10
        let sum = number.Sum()
        group ball by sum into box
        select box.Count()
    ).Max();
}