public class Solution
{
    public int[] CountPoints(int[][] points, int[][] queries) =>
    [..
        from q in queries
        let inCircle =
            from p in points
            let dx = p[0] - q[0]
            let dy = p[1] - q[1]
            where dx * dx + dy * dy <= q[2] * q[2]
            select p
        select inCircle.Count()
    ];
}