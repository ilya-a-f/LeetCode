using SparseVector = System.Collections.Generic.List<(int idx, int val)>;

public class Solution
{
    public class SparseMatrix
    {
        public List<SparseVector> vectors = new();

        public SparseMatrix(int[][] mat, bool transpose)
        {
            var rows = mat.Length;
            var cols = mat[0].Length;

            if (transpose)
                (rows, cols) = (cols, rows);

            for (var r = 0; r < rows; r++)
            {
                var vector = new SparseVector();
                vectors.Add(vector);

                for (var c = 0; c < cols; c++)
                    vector.Add((c, transpose ? mat[c][r] : mat[r][c]));
            }
        }
    }

    public int[][] Multiply(int[][] mat1, int[][] mat2)
    {
        var m = mat1.Length;
        var k = mat1[0].Length;
        var n = mat2[0].Length;
        var result = new int[m][];

        var matrix1 = new SparseMatrix(mat1, false);
        var matrix2 = new SparseMatrix(mat2, true);

        for (var r = 0; r < m; r++)
        for (var c = 0; c < n; c++)
        {
            result[r] ??= new int[n];
            result[r][c] = DotProduct(matrix1.vectors[r], matrix2.vectors[c]);
        }

        return result;
    }

    public static int DotProduct(SparseVector vec1, SparseVector vec2)
    {
        var result = 0;

        if (vec1 == null || vec1.Count == 0 ||
            vec2 == null || vec2.Count == 0)
            return result;

        for (int i = 0, j = 0; i < vec1.Count && j < vec2.Count;)
        {
            switch (vec1[i].idx - vec2[j].idx)
            {
                case < 0: i++; break;
                case > 0: j++; break;
                case 0: result += vec1[i++].val * vec2[j++].val; break;
            }
        }

        return result;
    }
}