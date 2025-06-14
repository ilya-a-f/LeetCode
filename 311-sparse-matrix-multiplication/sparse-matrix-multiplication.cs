public class Solution
{
    class Matrix
    {
        int rows = 0;
        int cols = 0;
        Dictionary<int, int> elems = new();

        public Matrix(int[][] mat)
        {
            rows = mat.Length;
            cols = mat[0].Length;

            for (var r = 0; r < rows; r++)
            for (var c = 0; c < cols; c++)
            {
                if (mat[r][c] != 0)
                    this[r, c] = mat[r][c];
            }
        }

        public int this[int r, int c]
        {
            get => elems.GetValueOrDefault(r * cols + c);
            set => elems[r * cols + c] = value;
        }
    }

    public int[][] Multiply(int[][] mat1, int[][] mat2)
    {
        var m = mat1.Length;
        var k = mat1[0].Length;
        var n = mat2[0].Length;
        
        var matrix1 = new Matrix(mat1);
        var matrix2 = new Matrix(mat2);
        var result = Array.ConvertAll(new int[m], _ => new int[n]);

        for (var r = 0; r < m; r++)
        for (var c = 0; c < n; c++)
        for (var i = 0; i < k; i++)
        {
            result[r][c] += matrix1[r, i] * matrix2[i, c];
        }

        return result;
    }
}