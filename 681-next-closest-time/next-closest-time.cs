public class Solution
{
    public string NextClosestTime(string time)
    {
        var digits = GetDigits(time);
        var tt = TimeOnly.ParseExact(time, "HH:mm");
        return Generate(digits)
            .Concat(Generate(digits))
            .SkipWhile(t => t != tt)
            .Skip(1)
            .First().ToString("HH:mm");
    }

    IEnumerable<TimeOnly> Generate(List<int> digits)
    {
        foreach (var h1 in digits)
        foreach (var h2 in digits)
        foreach (var m1 in digits)
        foreach (var m2 in digits)
        {
            var hh = h1 * 10 + h2;
            var mm = m1 * 10 + m2;
            if (hh < 24 && mm < 60)
                yield return new TimeOnly(hh, mm);
        }
    }

    List<int> GetDigits(string time)
    {
        var digits = new List<int>();
        var places = new[] { 0, 1, 3, 4 };

        for (var d = 0; d <= 9; d++)
        foreach (var place in places)
        {
            if (time[place] - '0' == d)
            {
                digits.Add(d);
                break;
            }
        }

        return digits;
    }
}