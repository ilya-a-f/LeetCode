public class Solution
{
    public int AreaOfMaxDiagonal(int[][] dimensions) =>
    (
        from dim in dimensions
        let l = dim[0]
        let w = dim[1]
        let diag = Math.Sqrt(Math.Pow(l, 2) + Math.Pow(w, 2))
        let area = l * w
        orderby diag descending, area descending
        select area
    ).First();
}