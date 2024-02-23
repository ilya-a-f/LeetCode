public class Solution
{
    public int DiagonalSum(int[][] mat)
    {
        var result =
            from i in Enumerable.Range(0, mat.Length)
            let j = mat.Length - i - 1
            let elem1 = mat[i][i]
            let isPrimDiag = i == j
            let elem2 = isPrimDiag ? 0 : mat[i][j]
            select elem1 + elem2;

        return result.Sum();
    }
}