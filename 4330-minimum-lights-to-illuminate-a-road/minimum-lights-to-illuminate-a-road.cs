public class Solution
{
    public int MinLights(int[] lights)
    {
        var n = lights.Length;
        var positions = new int[n + 1];
        for (var i = 0; i < n; i++)
        {
            var v = lights[i];
            if (v == 0)
                continue;

            var start = Math.Max(0, i - v);
            var end = Math.Min(n - 1, i + v);
            positions[start] += +1;
            positions[end + 1] += -1;
        }

        var current = 0;
        var result = 0;
        var length = 0;

        for (var i = 0; i <= n; i++)
        {
            current += positions[i];

            if (current != 0 || i == n)
            {
                result += (length + 2) / 3;
                length = 0;
            }
            else
                length += 1;
        }

        return result;
    }
}