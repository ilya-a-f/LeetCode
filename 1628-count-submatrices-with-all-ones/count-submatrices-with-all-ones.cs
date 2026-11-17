public class Solution
{
    public int NumSubmat(int[][] matrix)
    {
        var result = 0;
        var m = matrix.Length;
        var n = matrix[0].Length;
        var heights = new int[n];
        var stack = new Stack<int>();

        for (var r = 0; r < m; r++)
        {
            var sum = 0;
            stack.Clear();

            for (var c = 0; c < n; c++)
            {
                heights[c] = heights[c] * matrix[r][c] + matrix[r][c];

                while (stack.TryPeek(out var i)
                    && heights[i] > heights[c])
                {
                    var h = heights[stack.Pop()];

                    if (!stack.TryPeek(out var j))
                        j = -1;

                    sum -= (h - heights[c]) * (i - j);
                }

                stack.Push(c);
                sum += heights[c];
                result += sum;
            }
        }

        return result;
    }
}