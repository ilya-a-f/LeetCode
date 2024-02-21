public class Solution
{
    public IList<int> LuckyNumbers(int[][] matrix)
    {
        var minQ = from row in matrix select row.Min();
        var minS = minQ.ToHashSet();

        var result =
            from j in Enumerable.Range(0, matrix[0].Length)
            let column = from row in matrix select row[j]
            let max = column.Max()
            where minS.Contains(max)
            select max;

        return result.ToList();
    }
}