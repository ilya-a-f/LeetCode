public class Solution
{
    int[][] rects;
    int[] weights;

    public Solution(int[][] rects)
    {
        var sum = 0;
        this.rects = rects;
        this.weights = Array.ConvertAll(rects, r =>
        {
            var length = r[2] - r[0] + 1;
            var height = r[3] - r[1] + 1;
            return sum += length * height;
        });
    }

    public int[] Pick()
    {
        var random = Random.Shared.Next(weights[^1]);
        var index = Array.BinarySearch(weights, random);
        var upperBound = Math.Abs(index + 1);

        var a = rects[upperBound][0];
        var b = rects[upperBound][1];
        var x = rects[upperBound][2];
        var y = rects[upperBound][3];

        var u = Random.Shared.Next(a, x + 1);
        var v = Random.Shared.Next(b, y + 1);
        return [u, v];
    }
}