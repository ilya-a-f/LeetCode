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
                var minutes = i & 0b111111;
                if (hours < 12 && minutes <= 59)
                {
                    var time = $"{hours}:{minutes:d2}";
                    result.Add(time);
                }
            }
        }

        return result;
    }
}