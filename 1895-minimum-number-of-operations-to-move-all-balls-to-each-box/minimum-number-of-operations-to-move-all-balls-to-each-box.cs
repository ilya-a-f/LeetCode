public class Solution
{
    public int[] MinOperations(string boxes)
    {
        var n = boxes.Length;
        var result = new int[n];

        var leftMoves = 0;
        var leftBalls = 0;
        var rightMoves = 0;
        var rightBalls = 0;

        for (int i = 0; i < n; i++)
        {
            leftMoves += leftBalls;
            result[i] += leftMoves;
            leftBalls += boxes[i] - '0';

            var j = n - i - 1;
            rightMoves += rightBalls;
            result[j] += rightMoves;
            rightBalls += boxes[j] - '0';
        }

        return result;
    }
}