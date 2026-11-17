public class Solution
{
    public int NumSubmat(int[][] matrix)
    {
        var result = 0;
        var m = matrix.Length;
        var n = matrix[0].Length;
        var heights = new int[n];
        var stack = new Stack<int>(n);

        foreach (var row in matrix)
        {
            var area = 0;
            stack.Clear();

            for (var c = 0; c < n; c++)
            {
                heights[c] += row[c];
                heights[c] *= row[c];

                while (stack.TryPeek(out var i)
                    && heights[i] >= heights[c])
                {
                    var h = heights[stack.Pop()];

                    if (!stack.TryPeek(out var j))
                        j = -1;

                    area -= (i - j) * (h - heights[c]);
                }

                area += heights[c];
                result += area;
                stack.Push(c);
            }
        }

        return result;
    }
}