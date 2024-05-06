public class Solution
{
    public IList<string> ReadBinaryWatch(int turnedOn)
    {
        var result = new List<string>();

        for (var h = 0; h < 12; h++)
        for (var m = 0; m < 60; m++)
        {
            if (int.PopCount(h) + int.PopCount(m) == turnedOn)
                result.Add($"{h}:{m:d2}");
        }

        return result;
    }
}