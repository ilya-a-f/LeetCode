public class Solution
{
    public int AreaOfMaxDiagonal(int[][] dimensions) =>
    (
        from dim in dimensions
        let l = dim[0]
        let w = dim[1]
        let diag = Math.Sqrt(l * l + w * w)
        let area = l * w
        orderby diag descending, area descending
        select area
    ).First();
}