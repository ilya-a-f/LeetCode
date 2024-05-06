public class Solution
{
    public IList<string> ReadBinaryWatch(int turnedOn)
    {
        var result = new List<string>();
        int Pop(int n) => int.PopCount(n);

        for (var h = 0; h < 12; h++)
        for (var m = 0; m < 60; m++)
            if (Pop(h) + Pop(m) == turnedOn)
                result.Add($"{h}:{m:d2}");

        return result;
    }
}