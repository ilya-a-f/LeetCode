public class Solution
{
    public int[] MinOperations(string boxes)
    {
        var n = boxes.Length;
        var result = new int[n];
        var left = (Moves: 0, Balls: 0);
        var right = (Moves: 0, Balls: 0);

        for (int i = 0; i < n; i++)
        {
            result[i] += left.Moves;
            left.Balls += boxes[i] - '0';
            left.Moves += left.Balls;

            var j = n - i - 1;
            result[j] += right.Moves;
            right.Balls += boxes[j] - '0';
            right.Moves += right.Balls;
        }

        return result;
    }
}