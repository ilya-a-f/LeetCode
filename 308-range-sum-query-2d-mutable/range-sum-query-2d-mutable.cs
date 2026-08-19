public class NumMatrix
{

    private int[][] matrix;

    public NumMatrix(int[][] matrix)
    {
        this.matrix = matrix;
    }

    public void Update(int row, int col, int val)
    {
        matrix[row][col] = val;
    }

    public int SumRegion(int row1, int col1, int row2, int col2)
    {
        var result = 0;

        for (int r = row1; r <= row2; r++)
        for (int c = col1; c <= col2; c++)
            result += matrix[r][c];

        return result;
    }
}