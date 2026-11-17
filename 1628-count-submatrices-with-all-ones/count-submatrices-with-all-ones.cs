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
                heights[c] = matrix[r][c] == 1 ? heights[c] + 1 : 0;

                while (stack.Any() && heights[stack.Peek()] >= heights[c])
                {
                    var idx = stack.Pop();
                    var h = heights[idx];
                    var prev = stack.Any() ? stack.Peek() : -1;
                    sum -= (h - heights[c]) * (idx - prev);
                }

                stack.Push(c);
                sum += heights[c];
                result += sum;
            }
        }

        return result;
    }
}