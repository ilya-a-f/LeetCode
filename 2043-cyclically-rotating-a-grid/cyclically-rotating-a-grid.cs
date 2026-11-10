public class Solution
{
    public int[][] RotateGrid(int[][] grid, int k)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var layers = Math.Min(m, n) / 2;

        for (var layer = 0; layer < layers; layer++)
            RotateLayer(layer);

        return grid;

        void RotateLayer(int layer)
        {
            var top = layer;
            var left = layer;
            var right = n - layer - 1;
            var bottom = m - layer - 1;

            var width = right - left + 1;
            var height = bottom - top + 1;
            var length = 2 * (width + height - 2);
            var shift = k % length;

            if (shift != 0)
            {
                Reverse(0, shift - 1);
                Reverse(shift, length - 1);
                Reverse(0, length - 1);
            }

            void Reverse(int from, int to)
            {
                for (; from < to; from++, to--)
                {
                    ref var a = ref GetElement(from);
                    ref var b = ref GetElement(to);
                    (a, b) = (b, a);
                }
            }

            ref int GetElement(int pos)
            {
                if (pos <= width - 1)
                    return ref grid[top][left + pos];

                if ((pos -= width - 1) < height)
                    return ref grid[top + pos][right];

                if ((pos -= height - 1) < width)
                    return ref grid[bottom][right - pos];

                if ((pos -= width - 1) < height)
                    return ref grid[bottom - pos][left];

                throw new Exception("Unreachable code");
            }
        }
    }
}