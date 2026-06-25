public class Solution
{
    const int ExtraLight = 1;

    public int MinLights(int[] lights)
    {
        var n = lights.Length;
        var illuminationDiff = new int[n];

        for (var i = 0; i < n; i++)
        {
            if (lights[i] > 0)
            {
                PlaceLight(i, lights[i]);
            }
        }

        var result = 0;
        var illumination = 0;

        for (var i = 0; i < n; i++)
        {
            illumination += illuminationDiff[i];
            if (illumination != 0)
                continue;

            var pos = Math.Min(n - 1, i + ExtraLight);
            while (pos > i && lights[pos] > 0)
                pos--;

            PlaceLight(pos, ExtraLight);
            illumination += 1;
            result += 1;
        }

        return result;

        void PlaceLight(int pos, int radius)
        {
            lights[pos] = radius;
            var right = pos + radius + 1;
            var left = Math.Max(0, pos - radius);

            if (right < n)
                illuminationDiff[right] -= 1;

            if (left < n)
                illuminationDiff[left] += 1;
        }
    }
}