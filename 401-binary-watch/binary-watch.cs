public class Solution
{
    public IList<string> ReadBinaryWatch(int turnedOn)
    {
        var result = new List<string>();

        for (var h = 0; h < 12; h++)
        for (var m = 0; m < 60; m++)
            if (Bits(h) + Bits(m) == turnedOn)
                result.Add($"{h}:{m:d2}");

        return result;

        int Bits(int n) => int.PopCount(n);
    }
}