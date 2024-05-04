public class Solution
{
    public int NumSpecial(int[][] mat)
    {
        var rows = mat.Select(row => row);
        var row0 = rows.Select(row => row.Count(el => el == 1)).ToList();
        var cols = Enumerable.Range(0, mat[0].Length).Select(i => mat.Select(row => row[i]));
        var col0 = cols.Select(col => col.Count(el => el == 1)).ToList();

        Console.WriteLine($"rows={string.Join(", ", row0)}");
        Console.WriteLine($"cols={string.Join(", ", col0)}");

        var result = 0;
        for (var i = 0; i < mat.Length; i++)
        for (var j = 0; j < mat[0].Length; j++)
        {
            if (mat[i][j] == 1 && row0[i] == 1 && col0[j] == 1)
                result += 1;
        }

        return result;
    }
}