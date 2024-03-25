public class Solution
{
    public bool AreSimilar(int[][] mat, int k) =>
        Enumerable.Range(0, mat.Length).All(i =>
        {
            var row = mat[i];
            if (int.IsOddInteger(i))
            {
                return row.Concat(row).Skip(k % row.Length).Take(row.Length).SequenceEqual(row);
            }
            else
            {
                return row.Concat(row).Skip(k % row.Length).Take(row.Length).SequenceEqual(row);
            }
        });       
}