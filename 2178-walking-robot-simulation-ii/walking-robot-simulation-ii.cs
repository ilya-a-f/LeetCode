record struct Position(int[] Pos, string Dir);

public class Robot
{
    int w = 0, h = 0;
    int steps = 0, len = 0;
    List<Position> positions = new();

    public Robot(int width, int height)
    {
        w = width - 1;
        h = height - 1;
        len = (h + w) * 2;

        positions.Add(new ([0, 0], "South"));

        for (var i = 1; i <= w; i++)
            positions.Add(new ([i, 0], "East"));

        for (var i = 1; i <= h; i++)
            positions.Add(new ([w, i], "North"));

        for (var i = w - 1; i >= 0; i--)
            positions.Add(new ([i, h], "West"));

        for (var i = h - 1; i > 0; i--)
            positions.Add(new ([0, i], "South"));
    }

    public void Step(int num) => steps += num;

    public int[] GetPos() => positions[steps % len].Pos;

    public string GetDir() => steps == 0 ?
        "East" : positions[steps % len].Dir;
}