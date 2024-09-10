public class Robot
{
    int steps, k;
    List<(int[] Pos, string Dir)> positions;

    public Robot(int width, int height)
    {
        var w = width - 1;
        var h = height - 1;

        k = (h + w) * 2;
        positions = new(k + 1);

        for (var i = 1; i <= w; i++)
            positions.Add(new ([i, 0], "East"));

        for (var i = 1; i <= h; i++)
            positions.Add(new ([w, i], "North"));

        for (var i = w - 1; i >= 0; i--)
            positions.Add(new ([i, h], "West"));

        for (var i = h - 1; i >= 0; i--)
            positions.Add(new ([0, i], "South"));

        positions.Insert(0, positions[^1]);
        positions.RemoveAt(positions.Count - 1);
    }

    public void Step(int num) => steps += num;

    public int[] GetPos() => positions[steps % k].Pos;

    public string GetDir() => steps == 0 ? "East" : positions[steps % k].Dir;
}