public class Solution
{
    public string SimilarRGB(string color)
    {
        var colors = Enumerable.Range(0, 16).Select(i => i * 17);
        var result = "#";

        for (var i = 1; i < color.Length; i += 2)
        {
            var col = Convert.ToInt32($"{color[i]}{color[i + 1]}", 16);
            var new_col = colors.MinBy(c => Math.Abs(c - col));
            result += new_col.ToString("x2");
        }

        return result;
    }
}