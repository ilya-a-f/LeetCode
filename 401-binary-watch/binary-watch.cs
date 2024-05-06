public class Solution
{
    public IList<string> ReadBinaryWatch(int turnedOn)
    {
        var result = new List<string>();

        for (var i = 0; i < 1 << 10; i++)
        {
            if (int.PopCount(i) == turnedOn)
            {
                var hours = i >> 6;
                var minutes = i & 0x3F;

                if (hours < 12 && minutes < 60)
                    result.Add($"{hours}:{minutes:d2}");
            }
        }

        return result;
    }
}