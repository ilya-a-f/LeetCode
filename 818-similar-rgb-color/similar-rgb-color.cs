public class Solution
{
    public string SimilarRGB(string color)
    {
        var result = "#";
        var colors = Enumerable.Range(0, 16).Select(i => i * 17).ToArray();

        for (var i = 1; i < color.Length; i += 2)
        {
            var @old = Convert.ToInt32($"{color[i]}{color[i + 1]}", 16);
            var @new = colors.MinBy(c => Math.Abs(c - @old));
            result += @new.ToString("x2");
        }

        return result;
    }
}