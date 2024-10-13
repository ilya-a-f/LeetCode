public class Solution
{
    public string SimilarRGB(string color)
    {
        var result = "#";
        var colors = new int[16];
        
        for (var i = 0; i < 16; i++)
            colors[i] = i << 4 | i;

        for (var i = 1; i < color.Length; i += 2)
        {
            var @old = Convert.ToInt32($"{color[i]}{color[i + 1]}", 16);
            var @new = colors.MinBy(c => Math.Abs(c - @old));
            result += @new.ToString("x2");
        }

        return result;
    }
}