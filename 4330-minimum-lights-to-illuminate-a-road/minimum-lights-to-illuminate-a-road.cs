public class Solution
{
    const int ExtraLight = 1;

    public int MinLights(int[] lights)
    {
        var result = 0;
        var current = 0;
        var n = lights.Length;
        var positions = new int[n];

        for (var i = 0; i < n; i++)
        {
            if (lights[i] > 0)
            {
                PlaceLight(i, lights[i]);
            }
        }

        for (var i = 0; i < n; i++)
        {
            if ((current += positions[i]) != 0)
                continue;

            var pos = Math.Min(n - 1, i + ExtraLight);
            while (lights[pos] > 0)
                pos--;

            PlaceLight(pos, ExtraLight);
            current += 1;
            result += 1;
        }

        return result;

        void PlaceLight(int pos, int light)
        {            
            var beg = Math.Max(0, pos - light);
            var end = pos + light + 1;

            if (0 <= beg && beg < n)
                positions[beg] += 1;

            if (0 <= end && end < n)
                positions[end] -= 1;
        }
    }
}