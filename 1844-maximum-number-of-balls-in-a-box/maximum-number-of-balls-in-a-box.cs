public class Solution
{
    public int CountBalls(int lowLimit, int highLimit) =>
    (
        from ball in Enumerable.Range(lowLimit, highLimit - lowLimit + 1)
        let number = ball.ToString()
        let box = number.Sum(c => (int)c) - '0' * number.Length
        group box by box into gr
        select gr.Count()
    ).Max();
}