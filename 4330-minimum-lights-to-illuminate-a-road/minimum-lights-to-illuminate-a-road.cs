public class Solution
{
    public int MinLights(int[] lights)
    {
        var n = lights.Length;
        var positions = new int[n + 1];

        for (var i = 0; i < n; i++)
        {
            if (lights[i] > 0)
                PlaceLight(i, lights[i]);
        }

        var current = 0;
        var result = 0;

        for (var i = 0; i < n; i++)
        {
            current += positions[i];

            if (current == 0)
            {
                var pos = Math.Min(i + 1, n - 1);
                PlaceLight(pos, 1);
                current += 1;
                result += 1;
            }
        }

        return result;

        void PlaceLight(int pos, int light)
        {
            var start = Math.Max(0, pos - light);
            var end = Math.Min(n - 1, pos + light);
            positions[start] += +1;
            positions[end + 1] += -1;
        }
    }
}