public class Solution
{
    public IList<int> LuckyNumbers(int[][] matrix)
    {
        var minQ = from row in matrix select row.Min();
        var maxQ = from j in Enumerable.Range(0, matrix[0].Length)
            let column = from row in matrix select row[j]
            select column.Max();

        var min = minQ.ToHashSet();
        var max = maxQ.ToHashSet();

        min.IntersectWith(max);
        return min.ToList();
    }
}