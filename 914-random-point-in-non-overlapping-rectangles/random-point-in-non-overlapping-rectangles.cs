public class Solution
{
    public int[][] rects;
    public int[] weights;

    public Solution(int[][] rects)
    {
        var sum = 0;
        var lengths = Array.ConvertAll(rects, r => r[2] - r[0] + 1);
        var heights = Array.ConvertAll(rects, r => r[3] - r[1] + 1);

        this.rects = rects;
        this.weights = lengths.Zip(heights, (l, h) => sum += (l * h)).ToArray();

        Console.WriteLine(string.Join(", ", weights));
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