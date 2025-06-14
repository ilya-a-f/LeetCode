using SparseVector = System.Collections.Generic.List<(int col, int val)>;

public class Solution
{
    public class SparseMatrix
    {
        public SparseVector[] Rows;

        public SparseMatrix(int[][] mat)
        {
            var rows = mat.Length;
            var cols = mat[0].Length;
            Rows = new SparseVector[rows];

            for (var r = 0; r < rows; r++)
            for (var c = 0; c < cols; c++)
            {
                Rows[r] ??= new();
                Rows[r].Add((c, mat[r][c]));
            }
        }
    }

    public int[][] Multiply(int[][] mat1, int[][] mat2)
    {
        var m = mat1.Length;
        var k = mat1[0].Length;
        var n = mat2[0].Length;

        var matrix1 = new SparseMatrix(mat1);
        var matrix2 = new SparseMatrix(mat2);

        return Array.ConvertAll(matrix1.Rows, matrix1row =>        
        {            
            var resultRow = new int[n];

            foreach (var (col1, val1) in matrix1row)
            foreach (var (col2, val2) in matrix2.Rows[col1])
                resultRow[col2] += val1 * val2;

            return resultRow;
        });
    }
}