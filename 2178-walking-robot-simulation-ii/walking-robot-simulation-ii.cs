public class Robot
{
    int w = 0, h = 0;
    int steps = 0, len = 0;
    List<(int[] Pos, string Dir)> list = new();

    public Robot(int width, int height)
    {
        w = width - 1;
        h = height - 1;
        len = (h + w) * 2;

        list.Add(([0, 0], "South"));

        for (var i = 1; i <= w; i++)
            list.Add(([i, 0], "East"));

        for (var i = 1; i <= h; i++)
            list.Add(([w, i], "North"));

        for (var i = w - 1; i >= 0; i--)
            list.Add(([i, h], "West"));

        for (var i = h - 1; i > 0; i--)
            list.Add(([0, i], "South"));
    }

    public void Step(int num) => steps += num;

    public int[] GetPos() => list[steps % len].Pos;

    public string GetDir() => steps == 0 ? "East" : list[steps % len].Dir;
}