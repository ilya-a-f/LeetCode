using SparseVector = System.Collections.Generic.List<(int idx, int val)>;

public class Solution
{
    public class SparseMatrix
    {
        Dictionary<int, SparseVector> vectors = new();

        public SparseVector this[int r] => vectors.GetValueOrDefault(r);

        public SparseMatrix(int rows, int cols, Func<int, int, int> selector)
        {
            for (var r = 0; r < rows; r++)
            {
                var vector = new SparseVector();
            
                for (var c = 0; c < cols; c++)
                    vector.Add((c, selector(r, c)));
                
                if (vector.Count > 0)
                    vectors[r] = vector;
            }
        }
    }

    public int[][] Multiply(int[][] mat1, int[][] mat2)
    {
        var m = mat1.Length;
        var k = mat1[0].Length;
        var n = mat2[0].Length;

        var matrix1 = new SparseMatrix(m, k, (r, c) => mat1[r][c]);
        var matrix2 = new SparseMatrix(n, k, (r, c) => mat2[c][r]);

        var result = new int[m][];
        for (var r = 0; r < m; r++)
        for (var c = 0; c < n; c++)
        {
            result[r] ??= new int[n];
            result[r][c] = DotProduct(matrix1[r], matrix2[c]);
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