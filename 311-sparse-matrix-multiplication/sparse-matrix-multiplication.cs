using SparseVector = System.Collections.Generic.List<(int col, int val)>;

public class Solution
{
    public class SparseMatrix
    {
        public List<SparseVector> vectors = new();

        public SparseVector this[int r] => vectors[r];

        public SparseMatrix(int[][] mat)
        {
            var rows = mat.Length;
            var cols = mat[0].Length;

            for (var r = 0; r < rows; r++)
            {
                vectors.Add(new());

                for (var c = 0; c < cols; c++)
                    vectors[^1].Add((c, mat[r][c]));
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

        var result = matrix1.vectors.Select(vector =>        
        {            
            var row = new int[n];

            foreach (var (col1, val1) in vector)
            foreach (var (col2, val2) in matrix2[col1])
                row[col2] += val1 * val2;

            return row;
        });

        return result.ToArray();
    }
}