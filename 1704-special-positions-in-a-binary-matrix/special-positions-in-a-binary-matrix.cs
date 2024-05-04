public class Solution
{
    public int NumSpecial(int[][] mat)
    {
        var rows = new int[mat.Length];
        var cols = new int[mat[0].Length];

        for (var i = 0; i < mat.Length; i++)
        for (var j = 0; j < mat[0].Length; j++)
        {
            rows[i] += mat[i][j];
            cols[j] += mat[i][j];
        }

        //Console.WriteLine($"rows={string.Join(", ", rows)}");
        //Console.WriteLine($"cols={string.Join(", ", cols)}");

        var result = 0;
        for (var i = 0; i < mat.Length; i++)
        for (var j = 0; j < mat[0].Length; j++)
        {
            if (mat[i][j] == 1 && rows[i] == 1 && cols[j] == 1)
                result += 1;
        }

        return result;
    }
}