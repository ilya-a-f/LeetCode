public class Solution
{
    class Matrix
    {
        public readonly int rows = 0;
        public readonly int cols = 0;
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
        var matrix1 = new Matrix(mat1);
        var matrix2 = new Matrix(mat2);
        var result = new int[matrix1.rows][];

        for (var r = 0; r < matrix1.rows; r++)
        {
            result[r] = new int[matrix2.cols];

            for (var c = 0; c < matrix2.cols; c++)
            for (var i = 0; i < matrix1.cols; i++)
            {
                result[r][c] += matrix1[r, i] * matrix2[i, c];
            }
        }

        return result;
    }
}