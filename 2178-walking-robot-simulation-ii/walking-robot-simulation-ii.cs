public class Robot
{
    int width = 0;
    int height = 0;
    (int X, int Y) pos = (0, 0);
    (int X, int Y) dir = (1, 0);

    public Robot(int width, int height)
    {
        this.width = width;
        this.height = height;
    }

    public void Step(int num)
    {
        var len = (height - 1) * 2 + (width - 1) * 2;
        num %= len;

        if (pos is (0, 0))
            dir = (0, -1);

        while (num --> 0)
        {
            var (x, y) = (pos.X + dir.X, pos.Y + dir.Y);

            if (x < 0 || x >= width || y < 0 || y >= height)
                dir = (-dir.Y, dir.X);

            pos.X += dir.X;
            pos.Y += dir.Y;
        }
    }

    public int[] GetPos() => [pos.X, pos.Y];

    public string GetDir() => dir switch
    {
        (0,  1) => "North",
        (1,  0) => "East",
        (0, -1) => "South",
        (-1, 0) => "West",
    };
}