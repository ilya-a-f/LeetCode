public class Solution
{
    public int[][] Multiply(int[][] mat1, int[][] mat2)
    {
        var matrix1 = new SparseMatrix(mat1);
        var matrix2 = new SparseMatrix(mat2);
        return matrix1 * matrix2;
    }
}

public class SparseVector : List<(int col, int val)>
{
}

public class SparseMatrix
{
    readonly public int Rows;
    readonly public int Cols;
    readonly SparseVector[] Data;

    public SparseMatrix(int[][] mat)
    {
        Rows = mat.Length;
        Cols = mat[0].Length;
        Data = new SparseVector[Rows];

        for (var row = 0; row < Rows; row++)
        for (var col = 0; col < Cols; col++)
        {
            Data[row] ??= new();
            Data[row].Add((col, mat[row][col]));
        }
    }

    public SparseVector this[int r] => Data[r];

    public static int[][] operator * (SparseMatrix mat1, SparseMatrix mat2)
    {
        var product = new int[mat1.Rows][];

        for (var row = 0; row < mat1.Rows; row++)
        foreach (var (col1, val1) in mat1[row])
        foreach (var (col2, val2) in mat2[col1])
        {
            product[row] ??= new int[mat2.Cols];
            product[row][col2] += val1 * val2;
        }

        return product;
    }
}