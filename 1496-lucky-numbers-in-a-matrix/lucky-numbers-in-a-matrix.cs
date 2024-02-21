public class Solution
{
    public IList<int> LuckyNumbers(int[][] matrix)
    {
        var min = from row in matrix select row.Min();
        var set = min.ToHashSet();

        var result =
            from j in Enumerable.Range(0, matrix[0].Length)
            let column = from row in matrix select row[j]
            let max = column.Max()
            where set.Contains(max)
            select max;

        return result.ToList();
    }
}