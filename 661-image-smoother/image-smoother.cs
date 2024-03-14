public class Solution
{
    public int[][] ImageSmoother(int[][] img) =>
    (
        from i in Enumerable.Range(0, img.Length)
        let rows =
            from j in Enumerable.Range(0, img[0].Length)
            let points =
                from di in Enumerable.Range(i - 1, 3)
                from dj in Enumerable.Range(j - 1, 3)
                where di >= 0 && di < img.Length &&
                      dj >= 0 && dj < img[0].Length
                select img[di][dj]
            select (int)points.Average()
        select rows.ToArray()
    ).ToArray();
}