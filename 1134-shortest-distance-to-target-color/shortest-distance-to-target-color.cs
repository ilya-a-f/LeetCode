public class Solution
{
    public IList<int> ShortestDistanceColor(int[] colors, int[][] queries)
    {
        var dict = new Dictionary<int, List<int>>();

        for (var i = 0; i < colors.Length; i++)
        {
            var color = colors[i];
            if (!dict.TryGetValue(color, out var indices))
                dict[color] = indices = new();

            indices.Add(i);
        }

        return Array.ConvertAll(queries, q =>
        {
            var i = q[0];
            var c = q[1];

            if (!dict.TryGetValue(c, out var indices))
                return -1;
            
            var index = indices.BinarySearch(i);
            index = Math.Abs(index + 1);
            var next = index < indices.Count ? indices[index] : int.MaxValue;
            var prev = index >= 1 ? indices[index - 1] : int.MaxValue;
            return Math.Min(Math.Abs(next - i), Math.Abs(prev - i));
        });
    }
}