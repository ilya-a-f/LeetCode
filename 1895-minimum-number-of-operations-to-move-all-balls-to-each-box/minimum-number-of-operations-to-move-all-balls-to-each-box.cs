public class Solution
{
    public int[] MinOperations(string boxes)
    {
        var n = boxes.Length;
        var indexes = boxes.Select((box, i) => (box - '0') * i).Sum();
        var countOfOne = boxes.Select(box => box - '0').Sum();

        var result = new int[n];

        for (var i = 0; i < n; i++)
        for (var j = 0; j < n; j++)
        {
            var ball = boxes[j] - '0';
            result[i] += ball * Math.Abs(i - j);
        }

        return result;
    }
}