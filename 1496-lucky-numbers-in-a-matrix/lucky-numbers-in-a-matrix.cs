public class Solution
{
    public IList<int> LuckyNumbers(int[][] matrix)
    {
        var min = matrix.Select(row => row.Min()).ToHashSet();
        var result = from j in Enumerable.Range(0, matrix[0].Length)
            let column = from row in matrix select row[j]
            let max = column.Max()
            where min.Contains(max)
            select max;

        return result.ToList();
    }
}