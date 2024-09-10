public class Robot
{
    int w = 0;
    int h = 0;
    (int X, int Y) pos = (0, 0);
    (int X, int Y) dir = (1, 0);
    bool moved = false;

    public Robot(int width, int height)
    {
        w = width - 1;
        h = height - 1;
    }

    public void Step(int num)
    {
        moved = true;
        num %= (h + w) * 2;

        while (num --> 0)
        {
            var (x, y) = (pos.X + dir.X, pos.Y + dir.Y);

            if (x < 0 || x > w || y < 0 || y > h)
                dir = (-dir.Y, dir.X);

            pos.X += dir.X;
            pos.Y += dir.Y;
        }
    }

    public int[] GetPos() => [pos.X, pos.Y];

    public string GetDir() => !moved ? "East" : pos switch
    {
        var (x, y) when x != 0 && y == 0 => "East",
        var (x, y) when x == w && y != 0 => "North",
        var (x, y) when x != w && y == h => "West",
        var (x, y) when x == 0 && y != h => "South",
    };
}