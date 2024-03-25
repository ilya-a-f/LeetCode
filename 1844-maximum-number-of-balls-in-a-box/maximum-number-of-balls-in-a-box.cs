public class Solution
{
    public int CountBalls(int lowLimit, int highLimit)
    {
        var boxes = new int[BoxNumber(99999)+1];
        foreach (var ball in Enumerable.Range(lowLimit, highLimit - lowLimit + 1))
        {
            var number = BoxNumber(ball);
            boxes[number] += 1;
        }

        return boxes.Max();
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